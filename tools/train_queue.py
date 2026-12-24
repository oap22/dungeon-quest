#!/usr/bin/env python3
"""A shared queue for training runs on one machine. Standard Python only.

  train_queue.py add OWNER NAME [--cores 2] [--mem 3] [--gpu 0] [--first] [--dir DIR] [--env K=V ...] -- COMMAND...
  train_queue.py list [OWNER]        what waits, runs and ended
  train_queue.py log ID [LINES]      the end of a run's output
  train_queue.py stop ID...          stops a run of this queue, or takes it off the list
  train_queue.py again ID...         puts an ended run back in the list
  train_queue.py serve               the one process that starts runs. Keep it in tmux

OWNER is a short name for one line of work. Owners take turns, so a long list from one does not hold up another.
--first puts a run before the other runs of the same owner. It does not go before other owners.
--cores is a promise: the run is pinned to that many cores. --mem is in GB. --gpu is a share from 0 to 100.
A run starts when its cores, memory, GPU share and disk space are free. Work that is not from the queue counts as busy.
QUEST_QUEUE names the folder of the queue. Default: ~/.local/state/quest-queue
"""
import json, os, shutil, signal, sqlite3, subprocess, sys, time

HOME = os.environ.get("QUEST_QUEUE") or os.path.expanduser("~/.local/state/quest-queue")
CORES = os.cpu_count()
SPARE = 2        # cores that stay free for people and tools
LEAST = 8        # cores the queue may always use, however busy other work is
DISK = 15        # GB that must stay free on the disk
MEMORY = 10      # GB that must stay free


def base():
    os.makedirs(HOME + "/logs", exist_ok=True)
    db = sqlite3.connect(HOME + "/queue.db", timeout=30, isolation_level=None)
    db.row_factory = sqlite3.Row
    db.execute("""create table if not exists runs(id integer primary key, owner text, name text, command text, dir text, env text,
        cores int, mem real, gpu int, first int, state text default 'waiting', pid int, born int, pins text, code int, added real, started real, ended real)""")
    return db


def born(pid):
    """When a process started, so that a reused number is not mistaken for the run."""
    try:
        with open(f"/proc/{pid}/stat") as f:
            parts = f.read().rsplit(")", 1)[1].split()
        return None if parts[0] == "Z" else int(parts[19])
    except (OSError, IndexError):
        return None


def alive(r):
    """A run that ended before its start time was read has none, and counts as ended."""
    return r["born"] is not None and born(r["pid"]) == r["born"]


def group_time(groups):
    """Processor ticks used so far by all processes of these process groups."""
    total = 0
    for name in os.listdir("/proc"):
        if name.isdigit():
            try:
                with open(f"/proc/{name}/stat") as f:
                    p = f.read().rsplit(")", 1)[1].split()
                if int(p[2]) in groups:
                    total += int(p[11]) + int(p[12])
            except (OSError, IndexError):
                pass
    return total


def busy():
    with open("/proc/stat") as f:
        v = [int(x) for x in f.readline().split()[1:9]]
    return sum(v) - v[3] - v[4]


def free_memory():
    with open("/proc/meminfo") as f:
        return next(int(l.split()[1]) for l in f if l.startswith("MemAvailable")) / 1e6


def add(a):
    if "--" not in a:
        sys.exit("Put -- before the command")
    cut = a.index("--")
    a, command = a[:cut], a[cut + 1:]
    if len(a) < 2 or not command:
        sys.exit(__doc__)
    owner, name, opts, env = a[0], a[1], {"cores": 2, "mem": 3, "gpu": 0, "first": 0, "dir": os.getcwd()}, {}
    i = 2
    while i < len(a):
        key = a[i].lstrip("-")
        if key == "first":
            opts["first"] = 1; i += 1; continue
        if key == "env":
            k, v = a[i + 1].split("=", 1); env[k] = v
        elif key in opts:
            opts[key] = type(opts[key])(a[i + 1]) if key == "dir" else float(a[i + 1])
        else:
            sys.exit("Unknown option " + a[i])
        i += 2
    if not 1 <= opts["cores"] <= LEAST or not 0 <= opts["gpu"] <= 100:
        sys.exit(f"--cores goes from 1 to {LEAST} and --gpu from 0 to 100")
    at = base().execute("insert into runs(owner,name,command,dir,env,cores,mem,gpu,first,added) values(?,?,?,?,?,?,?,?,?,?)",
        (owner, name, json.dumps(command), os.path.abspath(opts["dir"]), json.dumps(env), int(opts["cores"]), opts["mem"], int(opts["gpu"]), opts["first"], time.time())).lastrowid
    print(at)


def show(owner=None):
    db, now = base(), time.time()
    for state in ("running", "waiting", "failed", "stopped", "done"):
        rows = db.execute("select * from runs where state=? and (? is null or owner=?) order by coalesce(ended,0) desc, id", (state, owner, owner)).fetchall()
        print(f"{state}: {len(rows)}")
        for r in rows[:40 if state in ("running", "waiting") else 8]:
            took = ((r["ended"] or now) - r["started"]) / 60 if r["started"] else 0
            print(f"  {r['id']:5} {r['owner']:12} {r['name']:40} {r['cores']} cores, {r['mem']:g} GB, GPU {r['gpu']}" + (f", {took:.0f} min" if took else "") + (f", code {r['code']}" if state == "failed" else ""))


def stop(ids):
    db = base()
    for i in ids:
        r = db.execute("select * from runs where id=?", (i,)).fetchone()
        if r is None:
            print(i, "is not in the queue"); continue
        if r["state"] == "running" and alive(r):
            os.killpg(r["pid"], signal.SIGTERM)
        if r["state"] in ("running", "waiting"):
            db.execute("update runs set state='stopped', ended=? where id=?", (time.time(), i))
        print(i, "stopped")


def start(db, r, pins):
    log = open(f"{HOME}/logs/{r['id']}.log", "ab")
    n = str(r["cores"])
    env = dict(os.environ, DOTNET_PROCESSOR_COUNT=n, DOTNET_gcServer="1" if r["cores"] > 1 else "0", OMP_NUM_THREADS=n, QUEST_RUN=str(r["id"]))
    env.update(json.loads(r["env"]))
    if not r["gpu"]:
        env["CUDA_VISIBLE_DEVICES"] = ""
    # The shell writes the exit code, so a queue that was restarted still learns how a run ended.
    code = f"{HOME}/logs/{r['id']}.code"
    if os.path.exists(code):
        os.remove(code)
    p = subprocess.Popen(["nice", "-n", "10", "taskset", "-c", ",".join(map(str, pins)), "sh", "-c", '"$@"; echo $? > "$0"', code] + json.loads(r["command"]),
        cwd=r["dir"], env=env, stdin=subprocess.DEVNULL, stdout=log, stderr=log, start_new_session=True)
    db.execute("update runs set state='running', pid=?, born=?, pins=?, started=?, ended=null, code=null where id=?", (p.pid, born(p.pid), json.dumps(pins), time.time(), r["id"]))
    print(time.strftime("%T"), "start", r["id"], r["owner"], r["name"], flush=True)
    return p


def serve():
    import fcntl
    db = base()
    lock = open(HOME + "/lock", "w")
    fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
    children, turn, front, others, last = {}, {}, {}, 0.0, None
    tick = os.sysconf("SC_CLK_TCK")
    while True:
        for p in list(children.values()):
            p.poll()
        for r in db.execute("select * from runs where state='running'").fetchall():
            if alive(r):
                continue
            try:
                with open(f"{HOME}/logs/{r['id']}.code") as f:
                    code = int(f.read())
            except (OSError, ValueError):
                code = -1
            db.execute("update runs set state=?, code=?, ended=? where id=? and state='running'", ("done" if code == 0 else "failed", code, time.time(), r["id"]))
            children.pop(r["id"], None)
            print(time.strftime("%T"), "end", r["id"], r["owner"], r["name"], code, flush=True)
        live = db.execute("select * from runs where state='running'").fetchall()
        # Cores that work outside the queue keeps busy, averaged over about a minute.
        ids = {r["pid"] for r in live}
        now = (time.time(), busy(), group_time(ids), ids)
        if last and last[3] == ids:
            seconds = (now[0] - last[0]) * tick
            others = .85 * others + .15 * max(0, (now[1] - last[1] - (now[2] - last[2])) / seconds)
        last = now
        cores = max(LEAST, CORES - SPARE - round(others)) - sum(r["cores"] for r in live)
        gpu = 100 - sum(r["gpu"] for r in live)
        # A run that just started has not taken its memory yet.
        memory = free_memory() - MEMORY - sum(r["mem"] for r in live if time.time() - r["started"] < 60)
        if shutil.disk_usage(HOME).free / 1e9 > DISK:
            waiting = db.execute("select * from runs where state='waiting' order by first desc, id").fetchall()
            waiting.sort(key=lambda r: (sum(l["cores"] for l in live if l["owner"] == r["owner"]), turn.get(r["owner"], 0), r["owner"], -r["first"], r["id"]))
            for r in waiting:
                if r["cores"] <= cores and r["mem"] <= memory and r["gpu"] <= gpu:
                    taken = {c for l in live for c in json.loads(l["pins"])}
                    # The high cores first. Work outside the queue is free to go where it likes.
                    pins = [c for c in reversed(range(CORES)) if c not in taken][:r["cores"]]
                    try:
                        children[r["id"]] = start(db, r, pins)
                    except OSError as e:
                        db.execute("update runs set state='failed', code=-1, ended=? where id=?", (time.time(), r["id"]))
                        print("could not start", r["id"], e, flush=True)
                    turn[r["owner"]] = time.time()
                    break
                # A large run would never start while small ones take every core that comes free. After two minutes at the front they wait for it.
                if r["gpu"] <= gpu:
                    front.setdefault(r["id"], time.time())
                    if time.time() - front[r["id"]] > 120:
                        break
        else:
            print(time.strftime("%T"), "the disk is too full to start a run", flush=True)
        time.sleep(3)


if __name__ == "__main__":
    what, rest = (sys.argv[1], sys.argv[2:]) if len(sys.argv) > 1 else ("", [])
    if what == "add": add(rest)
    elif what == "list": show(*rest[:1])
    elif what == "log": os.execvp("tail", ["tail", "-n", rest[1] if len(rest) > 1 else "30", f"{HOME}/logs/{int(rest[0])}.log"])
    elif what == "stop": stop(rest)
    elif what == "again":
        for i in rest: base().execute("update runs set state='waiting', started=null, ended=null where id=? and state in ('done','failed','stopped')", (i,))
    elif what == "serve": serve()
    else: sys.exit(__doc__)

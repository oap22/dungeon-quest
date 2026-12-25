#!/usr/bin/env python3
"""Trains many enemy nets for one boss at the same time on the GPU. Needs PyTorch with CUDA.

  gpu_school.py CHECKS.dll BOSS WORKDIR [--designs a,b] [--seeds 0,1,2,3,4] [--rates 30] [--passes 4] [--batch 16] [--rounds 2]
                [--people 1000] [--curiosity 35] [--judges 600] [--test]

It follows NetSchool.Train step by step, but every net of one design, for all seeds and learning rates, learns in one batch.
All fights run in C# (checks/FightJobs.cs), and so does every measurement. Only the arithmetic of learning is here, and --test
checks that it gives the same answers as Graph.cs. The runs have the same form as those of tools/train_designs.sh:
WORKDIR/runs/DESIGN/seedN/roundM.json, so QUEST_PUBLISH reads them too. A run with another setting has it in its name (DESIGN@rate60).
"""
import argparse, base64, csv, gc, json, math, os, signal, struct, subprocess, sys, time
import numpy as np
import torch

GPU = torch.device("cuda")
FACTS = 8


# ---- The nets. Each has a table of weights [runs, weights] in the same order as in Designs.cs.
class Table:
    def __init__(self, w): self.w, self.at = w, 0

    def layer(self, x, out, at=None):
        """A full layer of every run. x is [runs, ..., inputs]."""
        if at is None: at = self.at; self.at += (x.shape[-1] + 1) * out
        n, runs = x.shape[-1], x.shape[0]
        t = self.w[:, at:at + (n + 1) * out].view(runs, out, n + 1)
        flat = x.reshape(runs, -1, n)
        return torch.baddbmm(t[:, :, n].unsqueeze(1), flat, t[:, :, :n].transpose(1, 2)).view(*x.shape[:-1], out)


def size(n, out): return (n + 1) * out


def remember(w, ends):
    """The memory of a recurrent net before the first end and after each one: [runs, books, ends+1, memory]. w is [runs, 3, memory, inputs+1]."""
    R, B, T, E = ends.shape
    m = w.shape[2]
    x = ends.reshape(R, B * T, E)
    # The part of each layer that only reads the end of the attack does not wait for the memory.
    fixed = [torch.baddbmm(w[:, g, :, -1].unsqueeze(1), x, w[:, g, :, :E].transpose(1, 2)).view(R, B, T, m).unbind(2) for g in range(3)]
    back = [w[:, g, :, E:E + m].transpose(1, 2) for g in range(3)]
    h = x.new_zeros(R, B, m)
    all_h = [h]
    for k in range(T):
        renew = torch.sigmoid(torch.baddbmm(fixed[0][k], h, back[0]))
        look = torch.sigmoid(torch.baddbmm(fixed[1][k], h, back[1]))
        fresh = torch.tanh(torch.baddbmm(fixed[2][k], look * h, back[2]))
        h = torch.lerp(h, fresh, renew)
        all_h.append(h)
    return torch.stack(all_h, 2)


recorded, FULL = {}, [16]
def replay(w, ends):
    """The same as remember, but the GPU repeats a recording of all its small steps. Without it Python starts each one, which takes 15 times as long.
    Every recording takes hundreds of GB of the address space, though not of the memory, and the driver has room for a few dozen. So there are few sizes, and
    another design throws away the recordings of the last one."""
    books, T = ends.shape[1], -(-ends.shape[2] // 128) * 128
    ends = torch.nn.functional.pad(ends, (0, 0, 0, T - ends.shape[2], 0, max(FULL[0], books) - books))
    key = (*w.shape, *ends.shape)
    if key not in recorded:
        if any(k[:4] != key[:4] for k in recorded): forget()
        recorded[key] = torch.cuda.make_graphed_callables(remember, (torch.zeros_like(w).requires_grad_(), torch.zeros_like(ends)))
    return recorded[key](w, ends)[:, :books]


def forget():
    recorded.clear(); gc.collect(); torch.cuda.synchronize(); torch.cuda.empty_cache()


def recurrent(t, d, s, at):
    """The memory after each number of ends, then the guess with the memory of that moment."""
    states, m, hidden = s["States"], s["Memory"], s["Hidden"]
    n = d["ends"].shape[-1] + m
    w = t.w[:, at:at + 3 * size(n, m)].reshape(t.w.shape[0], 3, m, n + 1)
    seen_h = (replay if torch.is_grad_enabled() else remember)(w, d["ends"])
    now = torch.gather(seen_h, 2, d["past"].unsqueeze(-1).expand(-1, -1, -1, m))
    at += 3 * size(n, m)
    y = torch.tanh(t.layer(torch.cat([d["seen"][..., :states], now], -1), hidden, at))
    return t.layer(y, d["outputs"], at + size(states + m, hidden))


COUNCIL_OWN = False


def attention(t, d, s, at, book=None):
    states, length, width, hidden = s["States"], s["Length"], s["Width"], s["Hidden"]
    ends = d["ends"]
    label, ask = size(ends.shape[-1], width), size(states, width)
    book = at if book is None else book
    names, notes = torch.tanh(t.layer(ends, width, book)), torch.tanh(t.layer(ends, width, book + label))
    now = d["seen"][..., :states]
    question = t.layer(now, width, at + 2 * label)
    past, k = d["past"].float().unsqueeze(-1), torch.arange(ends.shape[2], device=GPU, dtype=torch.float32)
    # The newest end has age 0. The memory holds the last ones only.
    age = past - 1 - k                                                                 # [runs, books, choices, ends]
    known = (age >= 0) & (age < length)
    none = past == 0
    # With nothing to look back at, every end counts here, so that the numbers stay finite, and the answer is thrown away.
    fade = t.w[:, at + 2 * label + ask].view(-1, 1, 1, 1) / -length
    bias = (fade * age).masked_fill(~(known | none), -torch.inf)
    found = torch.nn.functional.scaled_dot_product_attention(question, names, notes, attn_mask=bias).masked_fill(none, 0)
    at += 2 * label + ask + 1
    y = torch.tanh(t.layer(torch.cat([now, found], -1), hidden, at))
    return t.layer(y, d["outputs"], at + size(states + width, hidden))


def layers(t, d, hidden, at):
    x = d["seen"]
    for h in hidden:
        y = torch.tanh(t.layer(x, h, at)); at += size(x.shape[-1], h); x = y
    return t.layer(x, d["outputs"], at)


def voices(kind, w, d, s):
    """The answers that training corrects. The first one, or the mean for an ensemble, is the guess of the net."""
    t, n, out = Table(w), d["seen"].shape[-1], d["outputs"]
    if kind == "linear": return [layers(t, d, [], 0)]
    if kind == "dense": return [layers(t, d, [s["Hidden"]], 0)]
    if kind == "deep": return [layers(t, d, [s["Hidden"], s["Second"]], 0)]
    if kind == "recurrent": return [recurrent(t, d, s, 0)]
    if kind == "attention": return [attention(t, d, s, 0)]
    if kind == "split":
        parts, at, i = [], 0, 1
        while f"Group{i}" in s:
            g = s[f"Group{i}"]
            parts.append(layers(t, dict(d, outputs=g), [s["Hidden"]], at)); at += size(n, s["Hidden"]) + size(s["Hidden"], g); i += 1
        return [torch.cat(parts, -1)]
    one = size(n, s.get("Hidden", 1)) + size(s.get("Hidden", 1), out)
    if kind == "ensemble": return [layers(t, d, [s["Hidden"]], k * one) for k in range(s["Members"])]
    if kind == "experts":
        gate = size(n - s["States"], s["Experts"])
        share = torch.softmax(t.layer(d["seen"][..., s["States"]:], s["Experts"], 0), -1)
        return [sum(share[..., k:k + 1] * layers(t, d, [s["Hidden"]], gate + k * one) for k in range(s["Experts"]))]
    if kind == "council":
        m, h, E = s["Memory"], s["Hidden"], d["ends"].shape[-1]
        share, at = torch.softmax(t.layer(d["seen"], 3, 0), -1), size(n, 3)
        a = layers(t, d, [s["Dense"]], at); at += size(n, s["Dense"]) + size(s["Dense"], out)
        b = recurrent(t, d, s, at); at += 3 * size(E + m, m) + size(s["States"] + m, h) + size(h, out)
        # Council.Observe in Designs.cs starts attention at weight 0, not at its own place. The shipped models learned that way.
        # A build where that is corrected needs --council-own. --test fails if the two do not match.
        c = attention(t, d, s, at, at if COUNCIL_OWN else 0)
        return [share[..., 0:1] * a + share[..., 1:2] * b + share[..., 2:3] * c, a, b, c]
    raise ValueError(kind)


def guess(kind, v): return sum(v) / len(v) if kind == "ensemble" else v[0]


# ---- The practice fights, as C# wrote them.
class Shelf:
    """Books of one seed, not yet on the GPU: per opponent the scored choices and the ends of attacks."""
    def __init__(self, file, inputs, outputs):
        raw = open(file, "rb").read()
        width, count = {0: inputs, 1: outputs + FACTS}, struct.unpack_from("<i", raw, 0)[0]
        step, at, starts, lengths = [13 + 4 * inputs, 13 + 4 * (outputs + FACTS)], 4, [], []
        # Only the place of every record is found one by one. numpy copies the records.
        for _ in range(count):
            n, = struct.unpack_from("<i", raw, at); at += 4
            lengths.append(n)
            for _ in range(n): starts.append(at); at += step[raw[at]]
        if at != len(raw): raise ValueError(f"{file} does not fit this boss")
        data, starts, book = np.frombuffer(raw, "u1"), np.array(starts, "i8"), np.repeat(np.arange(count), lengths)
        def field(where, skip, kind, n=1): return np.lib.stride_tricks.sliding_window_view(data, 4 * n)[where + skip].reshape(-1).view(kind).reshape(-1, n)
        facts = data[starts] == 1
        for kind, size_ in width.items():
            if (field(starts[facts == kind], 9, "<i4") != size_).any(): raise ValueError(f"{file} does not fit this boss")
        harm = field(starts, 5, "<f4")[:, 0]
        scored = ~facts & (harm == harm)
        def places(mask):
            """For every record, how many chosen ones came before it in its own book."""
            before = np.cumsum(mask) - mask
            first = np.concatenate([[0], np.cumsum(lengths)[:-1]]).astype("i8")
            # A book without records has no start of its own, and none of its records ask for one.
            return before - np.repeat(before[np.minimum(first, len(before) - 1)], lengths)
        c, e = places(scored), places(facts)
        N, C, T = count, int(np.bincount(book[scored], minlength=1).max()), max(int(np.bincount(book[facts], minlength=1).max()), 1)
        a = dict(seen=np.zeros((N, C, inputs), "f4"), out=np.zeros((N, C), "i8"), harm=np.zeros((N, C), "f4"), real=np.zeros((N, C), "f4"),
                 past=np.zeros((N, C), "i8"), ends=np.zeros((N, T, outputs + FACTS), "f4"))
        to = book[scored], c[scored]
        a["seen"][to], a["out"][to], a["harm"][to] = field(starts[scored], 13, "<f4", inputs), field(starts[scored], 1, "<i4")[:, 0], harm[scored]
        a["past"][to], a["real"][to] = e[scored], 1
        a["ends"][book[facts], e[facts]] = field(starts[facts], 13, "<f4", outputs + FACTS)
        self.a = {k: torch.from_numpy(v) for k, v in a.items()}
        self.n = N

    def take(self, rows):
        one = object.__new__(Shelf); one.a = {k: v[rows] for k, v in self.a.items()}; one.n = len(rows)
        return one


def longest(shelves, order, batch):
    """For each batch of this order, the most choices and the most ends in one of its books. The card is asked once for all batches."""
    data, place = shelves
    long = torch.stack([data["real"].sum(-1).long(), data["past"].amax(-1).clamp(min=1)], -1)[place.unsqueeze(1), order]
    return torch.stack([x.amax((0, 1)) for x in long.split(batch, 1)]).tolist()


def deal(shelves, rows, outputs, widths=None):
    """One batch for all runs: rows is [runs, books]. Shelves is one stack [seeds, books, ...], or a list of them with the run's own place."""
    data, place = shelves
    c, t = widths or longest(shelves, rows, rows.shape[1])[0]
    d = {k: v[:, :, :t if k == "ends" else c][place.unsqueeze(1), rows] for k, v in data.items()}
    d["outputs"] = outputs
    return d


def pile(runs):
    """[runs, books, ...] on the GPU, from a list of shelves for each run, with zeros after the shorter ones.
    Only the fights that learn now are on the GPU. Under WSL, a GPU that rests for half a second drops the memory of this process, and the next step waits
    until all of it is back: measured, 8 to 24 seconds with 22 GB. So read files first, and then copy everything at once."""
    B = max(sum(x.n for x in parts) for parts in runs)
    wide = {k: max(x.a[k].shape[1] for parts in runs for x in parts) for k in runs[0][0].a}
    all_ = {k: torch.zeros((len(runs), B, wide[k], *v.shape[2:]), dtype=v.dtype, device=GPU) for k, v in runs[0][0].a.items()}
    for i, parts in enumerate(runs):
        at = 0
        for x in parts:
            for k, v in x.a.items(): all_[k][i, at:at + x.n, :v.shape[1]].copy_(v)
            at += x.n
    return all_


def halves(rows, members):
    """Which nets of an ensemble learn from which opponent. The same rule as Study in NetSchool.cs."""
    salt = ((rows * 31 + 7) * 2654435761) & 0xffffffff
    return torch.stack([(salt >> (8 + k)) & 1 for k in range(members)], 0).float()


def pick(v, out): return torch.gather(v, -1, out.unsqueeze(-1)).squeeze(-1)


@torch.no_grad()
def exam(kind, shape, w, tests, outputs):
    data, place = tests
    n, wrong, count = data["seen"].shape[1], 0, 0
    for at in range(0, n, 64):
        rows = torch.arange(at, min(n, at + 64), device=GPU).expand(w.shape[0], -1)
        d = deal(tests, rows, outputs)
        miss = (pick(guess(kind, voices(kind, w, d, shape)), d["out"]) - d["harm"]) * d["real"]
        wrong = wrong + (miss ** 2).sum((1, 2)); count = count + d["real"].sum((1, 2))
    return wrong / count


class Group:
    """All runs of one design. They take the same number of steps, so they learn in one batch."""
    def __init__(self, plan, info, runs, args):
        self.plan, self.info, self.runs, self.args = plan, info, runs, args
        make = torch.Generator().manual_seed(0)
        rows = []
        for r in runs:
            make.manual_seed(83 + r["seed"])
            rows.append((torch.rand(plan["Weights"], generator=make) * 2 - 1) * (0 if plan["Kind"] == "linear" else .25))
        self.w = torch.stack(rows).to(GPU).requires_grad_()
        self.first, self.second, self.beat = torch.zeros_like(self.w), torch.zeros_like(self.w), 0
        self.dice = [torch.Generator().manual_seed(8300 + r["seed"]) for r in runs]
        self.rate = torch.tensor([r["rate"] / 10000 for r in runs], device=GPU).unsqueeze(1)
        self.curves = []

    def learn(self, level, shelves, tests):
        """One level. shelves and tests are (stack, place of each run in it, books of each run)."""
        kind, shape, out, args = self.plan["Kind"], self.plan["Shape"], self.info["Outputs"], self.args
        data, place, n = shelves
        readings = args.passes * (5 if level < 2 else 2 if level == 2 else 1)
        rate = self.rate * .6 ** max(0, level - 2)
        begin = exam(kind, shape, self.w, tests, out)
        self.curves.append((self.beat, level + 1, None, begin.cpu()))
        for reading in range(readings):
            calm = rate * (1 - .9 * reading / readings)
            order = torch.stack([torch.randperm(n, generator=g) for g in self.dice]).to(GPU)
            errors, widths = [], longest((data, place), order, args.batch)
            for at in range(0, n, args.batch):
                rows = order[:, at:at + args.batch]
                d = deal((data, place), rows, out, widths[at // args.batch])
                v = voices(kind, self.w, d, shape)
                count = d["real"].sum((1, 2)).clamp(min=1)
                marks = halves(rows, len(v)) if kind == "ensemble" else None
                loss = 0
                for k, one in enumerate(v):
                    wrong = ((pick(one, d["out"]) - d["harm"]) ** 2 * d["real"]).sum(2)
                    if k == 0: errors.append((wrong.sum(1) / count).detach())
                    if marks is not None: wrong = wrong * marks[k]
                    loss = loss + wrong.sum(1) / count
                g, = torch.autograd.grad(loss.sum(), self.w)
                self.beat += 1
                with torch.no_grad():
                    self.first.mul_(.9).add_(g, alpha=.1)
                    self.second.mul_(.999).addcmul_(g, g, value=.001)
                    self.w -= calm * (self.first / (1 - .9 ** self.beat)) / ((self.second / (1 - .999 ** self.beat)).sqrt() + 1e-8)
            self.curves.append((self.beat, level + 1, torch.stack(errors).cpu(), exam(kind, shape, self.w, tests, out).cpu()))
        return self.curves[-1][3]

    def save(self, level, fights, exams):
        for i, r in enumerate(self.runs):
            os.makedirs(r["home"], exist_ok=True)
            text = json.dumps({"Fights": fights, "Hits": None, "Exam": float(exams[i]), "Weights": base64.b64encode(self.w[i].detach().cpu().numpy().astype("<f4").tobytes()).decode()})
            with open(f"{r['home']}/round{level + 1}.json", "w") as f: f.write(text)

    def write_curves(self):
        for i, r in enumerate(self.runs):
            with open(r["home"] + "/loss.csv", "w", newline="") as f:
                out = csv.writer(f); out.writerow(["step", "level", "training error", "exam error"])
                for beat, level, errors, test in self.curves:
                    if errors is not None:
                        for k, e in enumerate(errors[:, i].tolist()): out.writerow([beat - len(errors) + k + 1, level, f"{e:.5f}", ""])
                    out.writerow([beat, level, "", f"{float(test[i]):.5f}"])


# ---- C# does all the fighting.
class Ring:
    """One C# process that fights for the whole run. It starts once, and it can fight for one design while the card learns another."""
    def __init__(self, args): self.args, self.child, self.done = args, None, set()

    def ask(self, jobs):
        """Puts these jobs behind the others and goes on at once. No job may read what another one in the ring writes."""
        if not jobs: return
        if self.child is None:
            # Two kinds of compiled code: quick at first, and later fitted to what the fights do most. The fights stay the same.
            # It may fit the code at once. By default it waits until no new code has run for a while.
            env = dict({"DOTNET_TieredCompilation": "1", "DOTNET_TieredPGO": "1", "DOTNET_TC_CallCountingDelayMs": "0"}, **os.environ)
            # The fights give way to this process, so that the card never waits for a core.
            self.child = subprocess.Popen(["nice", "-n", "5", "dotnet", self.args.checks], env=dict(env, QUEST_BOSS=self.args.boss, QUEST_JOBS="-"),
                stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True)
        self.child.stdin.write(json.dumps(jobs) + "\n"); self.child.stdin.flush()

    def wait(self, files):
        """Until all these files are there."""
        while not self.done.issuperset(files):
            line = self.child.stdout.readline()
            if not line: sys.exit(f"The fights stopped with code {self.child.wait()}")
            if line.startswith("done "): self.done.add(line[5:].rstrip("\n"))
            else: print(line, end="", flush=True)
        self.done.difference_update(files)

    def fight(self, jobs):
        self.ask(jobs); self.wait([j["Out"] for j in jobs])

    def close(self, stop=False):
        if self.child is None: return
        if stop: self.child.kill()
        else: self.child.stdin.close()
        self.child.wait(); self.child = None


def net(plan, run, level): return dict(Kind=plan["Kind"], Shape=plan["Shape"], Net=f"{run['home']}/round{level}.json")


def test(args, ring, info, pool):
    """Gives random nets of every design to both sides, and compares every answer."""
    ok = True
    shelf = pool.take(torch.arange(min(300, pool.n)))
    # The first 300 books for C#, cut from the same file.
    raw = open(f"{args.work}/pools/{args.seeds[0]}", "rb").read()
    at = 4
    for _ in range(shelf.n):
        n, = struct.unpack_from("<i", raw, at); at += 4
        for _ in range(n): at += 13 + 4 * struct.unpack_from("<i", raw, at + 9)[0]
    with open(f"{args.work}/few", "wb") as f: f.write(struct.pack("<i", shelf.n) + raw[4:at])
    for plan in info["Plans"]:
        w = torch.rand(1, plan["Weights"], generator=torch.Generator().manual_seed(5)) - .5
        with open(f"{args.work}/t.json", "w") as f: json.dump({"Weights": base64.b64encode(w.numpy().astype("<f4").tobytes()).decode()}, f)
        ring.fight([dict(Do="answers", Out=f"{args.work}/t.out", Kind=plan["Kind"], Shape=plan["Shape"], Net=f"{args.work}/t.json", Pool=f"{args.work}/few")])
        theirs = np.fromfile(f"{args.work}/t.out", "<f4")
        with torch.no_grad():
            d = deal((pile([[shelf]]), torch.zeros(1, dtype=torch.long, device=GPU)), torch.arange(shelf.n, device=GPU).unsqueeze(0), info["Outputs"])
            ours = pick(guess(plan["Kind"], voices(plan["Kind"], w.to(GPU), d, plan["Shape"])), d["out"])[d["real"] > 0].cpu().numpy()
        gap = float(np.abs(ours - theirs).max())
        ok &= len(ours) == len(theirs) and gap < 1e-4
        print(f"{plan['File']:10} {len(theirs)} answers, largest difference {gap:.1e}, typical answer {np.abs(theirs).mean():.2f}", flush=True)
    for f in ("few", "t.json", "t.out"): os.remove(f"{args.work}/{f}")
    if not ok: sys.exit("FAIL the GPU and the game give different answers")
    print("PASS the GPU and the game give the same answers")


def same_settings(args):
    """One folder holds one experiment, because its pools and finished runs are used again. The names of runs only tell design, rate, passes and batch."""
    file = args.work + "/settings.json"
    now = dict(boss=args.boss, **{k: v for k, v in sorted(os.environ.items()) if k.startswith("QUEST_") and k not in ("QUEST_RUN", "QUEST_QUEUE", "QUEST_THREADS", "QUEST_BUILT")})
    # A test only shares the pools, so it says nothing about the training.
    if not args.test: now.update(rounds=args.rounds, people=args.people, curiosity=args.curiosity, judges=args.judges, council_own=args.council_own)
    old = json.load(open(file)) if os.path.exists(file) else {}
    if not old and (os.listdir(args.work + "/pools") or os.path.exists(args.work + "/runs")):
        sys.exit(f"{args.work} has fights or runs but no settings.json, so nobody knows how they were made. Use a new folder")
    keys = {k for k in {*old, *now} if (k in old and k in now) or k.startswith("QUEST_")} if old else set()
    wrong = [f"{k} was {old.get(k)} and is now {now.get(k)}" for k in sorted(keys) if old.get(k) != now.get(k)]
    if wrong: sys.exit(f"{args.work} belongs to an experiment with other settings: {'; '.join(wrong)}. Use a new folder")
    with open(file, "w") as f: json.dump({**old, **now}, f)


def main():
    p = argparse.ArgumentParser()
    p.add_argument("checks"); p.add_argument("boss"); p.add_argument("work")
    numbers = lambda t: [int(x) for x in t.split(",")]
    p.add_argument("--designs", default="linear,dense-8,dense-24,dense-96,deep,split,experts,recurrent,attention,ensemble,council")
    p.add_argument("--seeds", type=numbers, default=[0, 1, 2, 3, 4]); p.add_argument("--rates", type=numbers, default=[30])
    for name, value in dict(passes=4, batch=16, rounds=2, people=1000, curiosity=35, judges=600).items(): p.add_argument("--" + name, type=int, default=value)
    p.add_argument("--test", action="store_true"); p.add_argument("--council-own", action="store_true")
    args = p.parse_args()
    global COUNCIL_OWN
    COUNCIL_OWN = args.council_own
    args.work, args.checks = os.path.abspath(args.work), os.path.abspath(args.checks)
    FULL[0] = args.batch
    os.makedirs(args.work + "/pools", exist_ok=True)
    same_settings(args)
    ring = Ring(args)
    # A run that is told to stop takes its fights with it. Otherwise they would go on writing into a folder that the next start uses.
    signal.signal(signal.SIGTERM, lambda *_: sys.exit(143))
    try: school(args, ring)
    except BaseException: ring.close(stop=True); raise
    ring.close()


def school(args, ring):
    # Fights: only the time that this process waits for them. They go on while the card learns.
    clock = {"learning": 0., "fights": 0., "reading": 0.}
    def timed(what, job):
        begin = time.time(); r = job(); torch.cuda.synchronize(); clock[what] += time.time() - begin; return r
    ring.fight([dict(Do="plans", Out=args.work + "/plans.json")])
    info = json.load(open(args.work + "/plans.json"))
    plans = {x["File"]: x for x in info["Plans"]}
    # Random choices, so these need no net. The same fights as those of QUEST_GATHER.
    missing = [s for s in args.seeds if not os.path.exists(f"{args.work}/pools/{s}")]
    timed("fights", lambda: ring.fight([dict(Do="gather", Out=f"{args.work}/pools/{s}", First=s * 1_000_000, People=int(os.environ.get("QUEST_PEOPLE") or 6000), Curiosity=1) for s in missing]))
    load = lambda f: Shelf(f, info["Inputs"], info["Outputs"])
    pools = timed("reading", lambda: [load(f"{args.work}/pools/{s}") for s in args.seeds])
    if args.test: return test(args, ring, info, pools[0])
    usual = args.rates == [30] and (args.passes, args.batch, args.rounds, args.people, args.curiosity) == (4, 16, 2, 1000, 35)
    size_ = min(x.n for x in pools)
    ends = [min(40, size_), min(400, size_), size_]
    for _ in range(args.rounds): ends.append(ends[-1] + args.people)
    k = torch.arange(size_)
    groups = []
    for name in args.designs.split(","):
        runs = [dict(seed=s, rate=r, home=f"{args.work}/runs/{name}{'' if usual else f'@rate{r}-passes{args.passes}-batch{args.batch}'}/seed{s}") for r in args.rates for s in args.seeds]
        if all(os.path.exists(f"{r['home']}/grade.json") for r in runs): continue
        groups.append(Group(plans[name], info, runs, args))
    def next_fights(g, level):
        """The fights of this design for a level, as soon as its nets of the level before are there. After the last level, the measurement."""
        if level < len(ends):
            for r in g.runs: r["fresh"] = f"{r['home']}/fights{level + 1}"
            ring.ask([dict(net(g.plan, r, level), Do="gather", Out=r["fresh"], First=r["seed"] * 1_000_000 + 500_000 + ends[level - 1], People=args.people, Curiosity=args.curiosity / 100) for r in g.runs])
        else: ring.ask([dict(net(g.plan, r, level), Do="grade", Out=r["home"] + "/score.json", First=880_000_000, People=args.judges) for r in g.runs])
    place = lambda g: torch.tensor([args.seeds.index(r["seed"]) for r in g.runs], device=GPU)
    # The first three levels learn from random choices, which all designs of a seed share.
    tests = pile([[x.take(k[k % 20 <= 1])] for x in pools])
    for level in range(3):
        books = k[(k < ends[level]) & (k % 20 > 1)]
        shelf = None                                                                   # so that two are never there at once
        shelf = pile([[x.take(books)] for x in pools])
        for g in groups:
            e = timed("learning", lambda: g.learn(level, (shelf, place(g), len(books)), (tests, place(g))))
            g.save(level, ends[level] * 3, e)
            if level == 2: next_fights(g, 3)
            print(f"{g.plan['File']} level {level + 1}: exam error {', '.join(f'{x:.4f}' for x in e.tolist())}", flush=True)
    # Then every net fights for itself.
    del shelf, tests
    old = [x.take(k[k % 20 > 1]) for x in pools]
    del pools
    own = {}
    for level in range(3, len(ends)):
        for g in groups:
            timed("fights", lambda: ring.wait([r["fresh"] for r in g.runs]))
            shelves, exams = [], []
            for r in g.runs:
                fresh = timed("reading", lambda: load(r["fresh"])); os.remove(r["fresh"])
                j = torch.arange(fresh.n); q = (ends[level - 1] + j) % 20
                own.setdefault(r["home"], []).append(fresh.take(j[q > 1]))
                shelves.append([old[args.seeds.index(r["seed"])]] + own[r["home"]]); exams.append([fresh.take(j[q <= 1])])
            each, books = torch.arange(len(g.runs), device=GPU), sum(x.n for x in shelves[0])
            shelves, exams = timed("reading", lambda: (pile(shelves), pile(exams)))
            e = timed("learning", lambda: g.learn(level, (shelves, each, books), (exams, each)))
            del shelves, exams
            g.save(level, ends[level] * 3, e)
            next_fights(g, level + 1)
            print(f"{g.plan['File']} level {level + 1}: exam error {', '.join(f'{x:.4f}' for x in e.tolist())}", flush=True)
    for g in groups:
        timed("fights", lambda: ring.wait([r["home"] + "/score.json" for r in g.runs]))
        g.write_curves()
        hits = []
        for r in g.runs:
            grade = json.load(open(r["home"] + "/score.json")); hits.append(grade["Hits"])
            last = f"{r['home']}/round{len(ends)}.json"
            page = json.load(open(last)); page["Hits"] = grade["Hits"]
            with open(last, "w") as f: json.dump(page, f)
            # The next start of a stopped run skips every run with a grade, so this name comes last, when all the rest is there.
            os.replace(r["home"] + "/score.json", r["home"] + "/grade.json")
        print(f"{g.plan['File']}: {', '.join(f'{h:.2f}' for h in hits)} hits a minute", flush=True)
    print("time: " + ", ".join(f"{a} {b:.0f} s" for a, b in clock.items()).replace("fights", "waiting for fights") + f". GPU memory {torch.cuda.max_memory_allocated() / 1e9:.1f} GB")


if __name__ == "__main__": main()

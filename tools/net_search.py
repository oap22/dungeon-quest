#!/usr/bin/env python3
"""Searches net designs and training settings for the enemy nets: it keeps a change that helps and drops one that does not. Standard Python only.

  net_search.py climb WORKDIR      runs generations until it is stopped. It can be started again and goes on where it was
  net_search.py report WORKDIR     prints every experiment and the climb so far
  net_search.py confirm WORKDIR    the best recipe against the first one, with new seeds and players that no step has seen

WORKDIR needs a folder bin with a built checks project (dotnet build -c Release checks). Every run goes through the shared queue:
QUEST_QUEUE_TOOL names train_queue.py, and QUEST_DOTNET the dotnet command. QUEST_BOSSES names the bosses, such as "azhar". Without it there are three. Every result also goes to WORKDIR/log.jsonl.

How a change is judged: each recipe trains with the same new seeds as the best one so far, for each boss, and meets the same simulated players.
The score is hits a minute on skilled players who keep moving, with one potion. One simulated player in six stops at some moment, and a boss beats most of those,
so they do not count. A change must win by more than two standard errors over all bosses and seeds, first in a short test and again with new seeds.
Hits in a whole fight against the same players must go up too, by the same rule, because a change that only shortens the fight also raises the hits a minute.
It must not win fewer fights against the skilled ones. Against ordinary players who keep moving it must not get weaker (see weaker), but it need not gain:
the goal is a foe that is harder for skilled players and not much harder for ordinary ones. If it wins over 10 points more of their fights, the log says so, and a person judges. Each generation has new seeds and new players.
The heat of the choice in the game (FoeMind.Heat) stays as it is: a lower one wins more but makes a foe easier to foresee, so that is for a person to choose.
"""
import json, math, os, random, subprocess, sys, time

BOSSES = os.environ.get("QUEST_BOSSES", "azhar auren caelan").split()
FIRST = dict(Kind="dense", Shape={"Hidden": 24}, Pool=6000, Round=1000, Rounds=2, Rate=.003, Fall=.6, Batch=16, Passes=4, Decay=0.0, Average=0.0,
             Forget=False, Curiosity=.35, LearnHeat=.07, SkillFrom=0.0, SkillTo=1.0)
KNOBS = dict(
    Pool=[600, 2000, 6000, 12000], Round=[500, 1000, 2000, 4000], Rounds=[1, 2, 4, 6], Rate=[.002, .003, .006, .01], Fall=[.4, .6, .8, 1.0],
    Batch=[4, 16, 64], Passes=[1, 2, 4, 8], Decay=[0.0, .003, .03], Average=[0.0, .99, .999], Forget=[False, True],
    Curiosity=[.1, .2, .35, .6], LearnHeat=[.02, .07, .2], SkillFrom=[0.0, .5, 1.0])
NETS = [("linear", {}), ("dense", {"Hidden": 8}), ("dense", {"Hidden": 24}), ("dense", {"Hidden": 96}), ("dense", {"Hidden": 256}),
        ("deep", {"Hidden": 48, "Second": 48}), ("split", {"Hidden": 12}), ("experts", {"Experts": 4, "Hidden": 12}), ("ensemble", {"Members": 6, "Hidden": 16}),
        ("recurrent", {"Memory": 24, "Hidden": 24}), ("recurrent", {"Memory": 48, "Hidden": 48}),
        ("attention", {"Length": 32, "Width": 16, "Hidden": 24}), ("attention", {"Length": 8, "Width": 16, "Hidden": 24}), ("attention", {"Length": 64, "Width": 32, "Hidden": 48}),
        ("council", {"Dense": 24, "Memory": 24, "Length": 32, "Width": 16, "Hidden": 24})]
# One boss alone needs more seeds to say something.
TRIES, SHORT, LONG, JUDGES = (10, 3, 8, 2000) if len(BOSSES) == 1 else (10, 2, 4, 1000)
# How many recipes go on after the first seed of the first test, and after the second one. Replayed on a full round of Azhar's climb and in a simulation,
# this and the stop half way through the second test cost about a quarter fewer runs, and find almost the same winners.
KEEP = (6, 4)
SEARCH_PLAYERS, FINAL_PLAYERS = 860_000_000, 1_200_000_000   # the final ones are only for confirm


def name_of(recipe):
    parts = [recipe["Kind"] + "".join(f"-{v}" for v in recipe["Shape"].values())]
    parts += [f"{k}={recipe[k]:g}" for k in KNOBS if recipe[k] != FIRST[k]]
    return " ".join(parts)


class Lab:
    def __init__(self, work):
        self.work = os.path.abspath(work)
        os.makedirs(self.work + "/trials", exist_ok=True)
        self.queue = os.environ["QUEST_QUEUE_TOOL"]
        self.dotnet = os.environ.get("QUEST_DOTNET", "dotnet")
        self.path = self.work + "/state.json"
        self.state = json.load(open(self.path)) if os.path.exists(self.path) else dict(generation=0, best=FIRST, tried=[], climb=[])

    def save(self):
        with open(self.path + ".part", "w") as f:
            json.dump(self.state, f, indent=1)
        os.replace(self.path + ".part", self.path)

    def log(self, row):
        with open(self.work + "/log.jsonl", "a") as f:
            f.write(json.dumps(dict(at=time.strftime("%F %T"), **row)) + "\n")

    def run(self, recipes, seeds, players, label, ordinary=True):
        """Trains and measures every recipe for each boss and seed. Returns {(name, boss, seed): (score, ordinary hits in a whole fight, fights won, error of the score, hits in a whole fight, ordinary fights won)}. All of them are about players who keep moving."""
        jobs = {}
        for recipe in recipes:
            for boss in BOSSES:
                for seed in seeds:
                    key = (name_of(recipe), boss, seed)
                    stem = f"{self.work}/trials/{label}-{abs(hash_of(key)):08x}"
                    if not os.path.exists(stem + ".json"):
                        with open(stem + ".json", "w") as f:
                            json.dump(dict(recipe, Boss=boss, Seed=seed, Judges=JUDGES, JudgesFrom=players, Pools=self.work + "/pools", Ordinary=ordinary), f)
                    if not os.path.exists(stem + ".result") and not os.path.exists(stem + ".id"):
                        out = subprocess.run([sys.executable, self.queue, "add", "designs", f"{label} {key[0]} {boss} {seed}", "--cores", "4", "--mem", "5", "--dir", self.work,
                                              "--env", f"QUEST_TRIAL={stem}.json", "--", self.dotnet, self.work + "/bin/Checks.dll"], capture_output=True, text=True, check=True).stdout.strip()
                        open(stem + ".id", "w").write(out)
                    jobs[key] = stem
        done = {}
        while len(done) < len(jobs):
            for key, stem in jobs.items():
                if key in done:
                    continue
                if os.path.exists(stem + ".result"):
                    with open(stem + ".result") as f:
                        page = json.load(f)
                    skilled = page["Pages"][0]
                    moving, still = skilled["Moving"], skilled["Stopping"]
                    easy = page["Pages"][1]["Moving"] if len(page["Pages"]) > 1 else dict(Rate=None, Whole=None, Wins=None)
                    done[key] = (moving["Rate"], easy["Whole"], moving["Wins"], moving["Error"], moving["Whole"], easy["Wins"])
                    self.log(dict(stage=label, recipe=key[0], boss=key[1], seed=key[2], players=players, hits=moving["Rate"], whole=moving["Whole"], length=moving["Seconds"], wins=moving["Wins"], ordinary_hits=easy["Rate"], ordinary_whole=easy["Whole"], ordinary_wins=easy["Wins"],
                                  stopping_wins=still and still["Wins"], stopping_hits=still and still["Rate"], exam=page["Losses"][-1]["Exam"], mean=page["Losses"][-1]["Mean"], weights=page["Weights"], seconds=page["Seconds"]))
                elif self.ended(stem):
                    # It broke or was stopped. That is a result too.
                    done[key] = None
                    self.log(dict(stage=label, recipe=key[0], boss=key[1], seed=key[2], failed=True))
            time.sleep(10)
        return done

    def ended(self, stem):
        import sqlite3
        home = os.environ.get("QUEST_QUEUE") or os.path.expanduser("~/.local/state/quest-queue")
        row = sqlite3.connect(home + "/queue.db", timeout=30).execute("select state from runs where id=?", (open(stem + ".id").read(),)).fetchone()
        return row is not None and row[0] in ("failed", "stopped", "done") and not os.path.exists(stem + ".result")

    def clear(self, label):
        """The practice fights are large and belong to one generation."""
        import shutil
        shutil.rmtree(self.work + "/pools", ignore_errors=True)


def hash_of(key):
    import zlib
    return zlib.crc32(repr(key).encode())


def gain(results, one, other, seeds, field=0):
    """The mean difference over all bosses and seeds, and its standard error. The error of a boss is about the seeds, so bosses that differ do not widen it."""
    means, errors = [], []
    for boss in BOSSES:
        d = []
        for seed in seeds:
            a, b = results.get((one, boss, seed)), results.get((other, boss, seed))
            if a is None or b is None:
                return -1.0, 0.0
            d.append(a[field] - b[field])
        m = sum(d) / len(d)
        means.append(m)
        errors.append(sum((x - m) ** 2 for x in d) / max(1, len(d) - 1) / len(d))
    # With few seeds the spread is a poor guess, so the score never counts as surer than half of the noise of the fights themselves.
    least = 0
    if field == 0:
        noise = [r[3] ** 2 for k, r in results.items() if k[0] in (one, other) and k[2] in seeds and r]
        least = 2 * sum(noise) / len(noise) / len(seeds) / 4
    return sum(means) / len(means), math.sqrt(sum(max(e, least) for e in errors)) / len(errors)


def children(best, tried, dice, designs=TRIES):
    """Changes of one thing, or sometimes two, that were not tried from this recipe before. At most so many of the single changes are another net design."""
    all_ = []
    for kind, shape in NETS:
        if (kind, shape) != (best["Kind"], best["Shape"]):
            all_.append(dict(best, Kind=kind, Shape=shape))
    for knob, values in KNOBS.items():
        all_ += [dict(best, **{knob: v}) for v in values if v != best[knob]]
    fresh = [r for r in all_ if name_of(r) not in tried]
    dice.shuffle(fresh)
    nets = [r for r in fresh if (r["Kind"], r["Shape"]) != (best["Kind"], best["Shape"])]
    fresh = [r for r in fresh if r not in nets[designs:]]
    picked = fresh[:TRIES - 2]
    while len(picked) < TRIES:
        a, b = dice.sample(all_, 2)
        two = dict(best)
        for r in (a, b):
            two.update({k: v for k, v in r.items() if v != best[k]})
        if name_of(two) not in tried and all(name_of(two) != name_of(p) for p in picked):
            picked.append(two)
    return picked


def weaker(whole, wins, usual):
    """Did the foe get weaker against ordinary players who move? The same rule as in checks/BossSuite.cs: the wins decide, and may fall by two
    errors but never by more than 2 points. If the old one wins almost none or almost all fights, hits in a whole fight count too."""
    return wins[0] < -min(2 * wins[1], .02) or (not .1 <= usual <= .9 and whole[0] < -2 * whole[1])


def first_test(run, best, picked, seeds):
    """One seed at a time, and after each one the recipes that are clearly behind drop out. Returns up to three recipes that are ahead, the best one first, and a row for each recipe.
    run trains and measures recipes with some seeds."""
    mine, live, results, rows = name_of(best), picked, {}, []
    for i, seed in enumerate(seeds):
        results.update(run([best] + live, [seed]))
        so_far = seeds[:i + 1]
        live = sorted(live, key=lambda r: -gain(results, name_of(r), mine, so_far)[0])
        if i + 1 < len(seeds):
            out, live = live[KEEP[i]:], live[:KEEP[i]]
            rows = [(f"dropped after {i + 1}: " + name_of(r),) + gain(results, name_of(r), mine, so_far) for r in out] + rows
    rows = [(name_of(r),) + gain(results, name_of(r), mine, seeds) for r in live] + rows
    return [r for r in live[:3] if gain(results, name_of(r), mine, seeds)[0] > 0], rows


def second_test(run, best, good, seeds):
    """New seeds. A recipe that is not ahead half way stops there, and the best one stops too if none is left. Returns the results, the recipes with all seeds, and rows for those that stopped."""
    mine, half = name_of(best), seeds[:len(seeds) // 2]
    results = dict(run([best] + good, half))
    stay = [r for r in good if gain(results, name_of(r), mine, half)[0] > 0]
    rows = [("stopped half way: " + name_of(r),) + gain(results, name_of(r), mine, half) for r in good if r not in stay]
    if stay:
        results.update(run([best] + stay, seeds[len(half):]))
    return results, stay, rows


def climb(work):
    lab = Lab(work)
    while True:
        s = lab.state
        g, best = s["generation"], s["best"]
        dice = random.Random(g)
        picked = children(best, s["tried"], dice, TRIES if g < 2 else 1)  # 880 nets on eight bosses: the design changes about 1 % of the hits
        players = SEARCH_PLAYERS + g * 2 * JUDGES
        seeds = [100 + (g * (SHORT + LONG) + i) % 500 for i in range(SHORT)]
        mine = name_of(best)
        good, rows = first_test(lambda recipes, some: lab.run(recipes, some, players, f"g{g}a", ordinary=False), best, picked, seeds)
        winner = None
        if good:
            more = [100 + (g * (SHORT + LONG) + SHORT + i) % 500 for i in range(LONG)]
            again, good, stopped = second_test(lambda recipes, some: lab.run(recipes, some, players + JUDGES, f"g{g}b"), best, good, more)
            rows += stopped
        if good:
            # Only the second test decides: the first one picked the lucky ones.
            tests = [(r,) + tuple(gain(again, name_of(r), mine, more, field) for field in (0, 1, 2, 4, 5)) for r in good]
            rows += [("again: " + name_of(r),) + a + o + w + h + n for r, a, o, w, h, n in tests]
            # Three tries at 2.4 errors are about as strict as one at 2.
            usual = sum(again[(mine, boss, seed)][5] for boss in BOSSES for seed in more) / len(BOSSES) / len(more)
            passed = [(a[0], i) for i, (r, a, o, w, h, n) in enumerate(tests) if a[0] > 2.4 * a[1] and h[0] > 2.4 * h[1] and w[0] >= -2 * w[1] and not weaker(o, n, usual)]
            if passed:
                winner = tests[max(passed)[1]][0]
                more_wins = tests[max(passed)[1]][5][0]
                if more_wins > .1:
                    print(f"WARNING {name_of(winner)} wins {more_wins * 100:.1f} points more often against ordinary players", flush=True)
        s["tried"] = [] if winner else s["tried"] + [name_of(r) for r in picked]
        s["climb"].append(dict(generation=g, best=mine, rows=rows, winner=name_of(winner) if winner else None))
        s["best"], s["generation"] = winner or best, g + 1
        lab.save()
        lab.clear(g)
        print(f"generation {g}: {'kept ' + name_of(winner) if winner else 'no change'}", flush=True)
        for row in rows:
            print("   " + row[0].ljust(50) + "  ".join(f"{x:+.3f}" for x in row[1:]), flush=True)


def confirm(work):
    lab = Lab(work)
    seeds = list(range(700, 710))
    best, first = lab.state["best"], FIRST
    results = lab.run([best, first], seeds, FINAL_PLAYERS, f"final{lab.state['generation']}")
    for field, what in ((0, "hits a minute on skilled players who move"), (1, "hits in a whole fight on ordinary players who move"), (5, "share of fights won against ordinary players who move"), (2, "share of fights won against skilled players who move"), (4, "hits in a whole fight on skilled players who move")):
        m, e = gain(results, name_of(best), name_of(first), seeds, field)
        print(f"{name_of(best)} against {name_of(first)}, {what}: {m:+.4f} +- {e:.4f}")


def report(work):
    lab = Lab(work)
    for step in lab.state["climb"]:
        print(f"generation {step['generation']} from {step['best']}: {'kept ' + step['winner'] if step['winner'] else 'no change'}")
        for row in step["rows"]:
            print("   " + row[0].ljust(50) + "  ".join(f"{x:+.3f}" for x in row[1:]))
    print("best now:", name_of(lab.state["best"]))


if __name__ == "__main__":
    if len(sys.argv) != 3 or sys.argv[1] not in ("climb", "report", "confirm"):
        sys.exit(__doc__)
    dict(climb=climb, report=report, confirm=confirm)[sys.argv[1]](sys.argv[2])

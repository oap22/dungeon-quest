#!/usr/bin/env python3
"""Trains one net to play the traveller against the bosses, with PPO. Needs PyTorch, NumPy and pythonnet.

  train_hero.py train NAME [--bosses "Aldren,Rat King"] [--steps 50000000] [--teach 0] [--resume] ...
  train_hero.py measure NAME [--each 200]       the best net of a run, on new fights

Build the rules first: dotnet build checks -c Release
A run writes to .local/hero/NAME: log.csv, bosses.csv, last.pt (to go on with --resume) and best.pt.
docs/handoffs/hero-agent.md explains the choices.

The fights run in C# (checks/HeroEnv.cs). Only the arithmetic of learning is here.
"""
import argparse
import csv
import json
import math
import os
import pathlib
import time

import numpy as np
import torch
import torch.nn as nn
import torch.nn.functional as F

from hero_env import FELL, LATE, WON, HeroEnv

HOME = pathlib.Path(__file__).resolve().parent.parent / ".local" / "hero"
# Three groups of fights that never mix: to learn, to pick the best net, and to report.
CHOOSE, REPORT = 1_000_001, 2_000_003


# ---- The net
class Hero(nn.Module):
    """The two maps go through small filters and the facts through a plain layer. The player and the judge share nothing.
    The judge guesses how a fight will end. It is only used in training, so it may know which boss it is."""

    def __init__(self, size, side, moves, deeds, bosses, width=256):
        super().__init__()
        self.shape = dict(size=size, side=side, moves=moves, deeds=deeds, bosses=bosses, width=width)
        self.side, self.moves, self.bosses, self.facts = side, moves, bosses, size - 2 * side * side
        self.player, self.judge = self._body(0, moves + deeds, .01), self._body(bosses, 1, 1.)

    def _body(self, extra, out, scale):
        width, left = self.shape["width"], ((self.side - 1) // 2 - 1) // 2
        eyes = nn.Sequential(nn.Conv2d(2, 16, 3, 2), nn.ReLU(), nn.Conv2d(16, 32, 3, 2), nn.ReLU(), nn.Flatten())
        body = nn.ModuleDict(dict(eyes=eyes, facts=nn.Linear(self.facts + extra, width), mix=nn.Linear(width + 32 * left * left, width), out=nn.Linear(width, out)))
        for layer in body.modules():
            if isinstance(layer, (nn.Linear, nn.Conv2d)):
                nn.init.orthogonal_(layer.weight, math.sqrt(2))
                nn.init.zeros_(layer.bias)
        nn.init.orthogonal_(body["out"].weight, scale)
        return body

    def _run(self, body, seen, *more):
        maps = body["eyes"](seen[:, self.facts:].reshape(-1, 2, self.side, self.side))
        facts = F.relu(body["facts"](torch.cat([seen[:, :self.facts], *more], 1)))
        return body["out"](F.relu(body["mix"](torch.cat([facts, maps], 1))))

    def presses(self, seen, allowed):
        """The log chance of each move and of each deed. A press that does nothing has no chance."""
        scores = self._run(self.player, seen).masked_fill(~allowed, -1e9)
        return F.log_softmax(scores[:, :self.moves], 1), F.log_softmax(scores[:, self.moves:], 1)

    def worth(self, seen, boss):
        return self._run(self.judge, seen, F.one_hot(boss, self.bosses).float())[:, 0]


def pick(chances, dice):
    """One draw from each row of log chances."""
    noise = torch.rand(chances.shape, generator=dice, device=chances.device).clamp_(1e-9, 1 - 1e-7)
    return (chances - (-noise.log()).log()).argmax(1)


def of(chances, picked):
    return chances.gather(1, picked[:, None])[:, 0]


# ---- The arithmetic of PPO
def advantages(reward, worth, after, ended, discount, trace):
    """How much better each decision went than the judge expected. All are [time, fights].
    after: the worth of what came next. It is 0 after a win or a fall, and the judge's guess of the last view where the time ran out.
    ended: the next row belongs to another fight, for any of the three reasons."""
    better, run = torch.zeros_like(reward), torch.zeros_like(reward[0])
    for t in reversed(range(len(reward))):
        run = reward[t] + discount * after[t] - worth[t] + discount * trace * ~ended[t] * run
        better[t] = run
    return better


class Trainer:
    def __init__(self, options, folder):
        self.o, self.folder = options, folder
        self.device = torch.device(options.device)
        torch.manual_seed(options.seed)
        self.dice = torch.Generator(self.device).manual_seed(options.seed)
        self.env = HeroEnv(options.fights, options.bosses, options.weapons, options.seed, seconds=options.seconds,
                           late_starts=options.late_starts, discount=options.discount, cores=options.cores)
        self.net = Hero(self.env.size, self.env.side, self.env.moves, self.env.deeds, len(self.env.bosses), options.width).to(self.device)
        self.adam = torch.optim.Adam(self.net.parameters(), options.rate, eps=1e-5)
        self.done, self.best = 0, -1.
        self.boss = self.take(self.env.tasks).long()

    def take(self, array):
        return torch.from_numpy(array.copy()).to(self.device)

    def fight(self):
        """One stretch of every fight, played by the net as it is now."""
        o, env, rows = self.o, self.env, []
        teach = self.teaching()
        ends = np.zeros(4, int)
        for _ in range(o.stretch):
            seen, allowed = self.take(env.seen), self.take(env.allowed).bool()
            with torch.no_grad():
                moves, deeds = self.net.presses(seen, allowed)
                move, deed = pick(moves, self.dice), pick(deeds, self.dice)
                worth = self.net.worth(seen, self.boss)
            row = dict(seen=seen, allowed=allowed, move=move, deed=deed, chance=of(moves, move) + of(deeds, deed), worth=worth)
            if teach > 0:
                lesson = self.take(env.script()).long()
                # The script may ask for a press that does nothing now. The game takes that as no press.
                works = allowed[:, env.moves:].gather(1, lesson[:, 1:])[:, 0]
                row.update(shown_move=lesson[:, 0], shown_deed=lesson[:, 1] * works)
            env.step(torch.stack([move, deed], 1).cpu().numpy())
            ends += np.bincount(env.ends, minlength=4)
            row.update(reward=self.take(env.reward), ended=self.take(env.ends != 0), after=torch.zeros_like(worth))
            late = np.flatnonzero(env.ends == LATE)
            if len(late):
                with torch.no_grad():
                    row["after"][late] = self.net.worth(self.take(env.last[late]), self.boss[late])
            rows.append(row)
        data = {key: torch.stack([row[key] for row in rows]) for key in rows[0]}
        with torch.no_grad():
            following = torch.cat([data["worth"][1:], self.net.worth(self.take(env.seen), self.boss)[None]])
        data["after"] = torch.where(data["ended"], data["after"], following)
        data["better"] = advantages(data["reward"], data["worth"], data["after"], data["ended"], o.discount, o.trace)
        data["goal"] = data["better"] + data["worth"]
        data["boss"] = self.boss.expand(o.stretch, -1)
        self.done += o.stretch * env.count
        return {key: value.reshape(-1, *value.shape[2:]) for key, value in data.items()}, ends

    def teaching(self):
        """How much the script still counts. It fades to nothing, so the net can become better than the script."""
        return self.o.teach * max(0., 1 - self.done / max(1, self.o.teach_for)) if self.o.teach > 0 else 0.

    def learn(self, data):
        o, teach = self.o, self.teaching()
        for group in self.adam.param_groups:
            group["lr"] = o.rate * max(.05, 1 - self.done / o.steps)
        sums, count = np.zeros(4), 0
        for _ in range(o.passes):
            for part in torch.randperm(len(data["seen"]), device=self.device).split(o.batch):
                d = {key: value[part] for key, value in data.items()}
                moves, deeds = self.net.presses(d["seen"], d["allowed"])
                change = of(moves, d["move"]) + of(deeds, d["deed"]) - d["chance"]
                ratio = change.exp()
                better = (d["better"] - d["better"].mean()) / (d["better"].std() + 1e-8)
                act = -torch.min(ratio * better, ratio.clamp(1 - o.clip, 1 + o.clip) * better).mean()
                judge = .5 * (self.net.worth(d["seen"], d["boss"]) - d["goal"]).square().mean()
                spread = -((moves.exp() * moves).sum(1) + (deeds.exp() * deeds).sum(1)).mean()
                loss = act + judge - o.spread * spread
                if teach > 0 and "shown_move" in d:
                    loss = loss - teach * (of(moves, d["shown_move"]) + of(deeds, d["shown_deed"])).mean()
                self.adam.zero_grad()
                loss.backward()
                # The player and the judge share nothing, so a big step of one must not shrink the other.
                nn.utils.clip_grad_norm_(self.net.player.parameters(), .5)
                nn.utils.clip_grad_norm_(self.net.judge.parameters(), .5)
                self.adam.step()
                with torch.no_grad():
                    moved = (ratio - 1 - change).mean().item()
                sums += [act.item(), judge.item(), spread.item(), moved]
                count += 1
            # The net has moved too far from the one that fought. These fights teach it nothing true any more.
            if moved > o.far:
                break
        return sums / count

    def save(self, name, **more):
        state = dict(net=self.net.state_dict(), shape=self.net.shape, names=self.env.names, bosses=self.env.bosses, options=vars(self.o),
                     done=self.done, best=self.best, **more)
        torch.save(state, self.folder / (name + ".tmp"))
        os.replace(self.folder / (name + ".tmp"), self.folder / name)

    def resume(self):
        state = torch.load(self.folder / "last.pt", map_location=self.device, weights_only=True)
        same_view(state, self.env)
        if state["bosses"] != self.env.bosses:
            raise SystemExit("This run was for other bosses: " + ", ".join(state["bosses"]))
        self.net.load_state_dict(state["net"])
        self.adam.load_state_dict(state["adam"])
        self.done, self.best = state["done"], state["best"]
        # New fights, not the first ones again.
        self.env.reset(self.o.seed + self.done % 1_000_000)
        self.dice.manual_seed(self.o.seed + self.done)

    def run(self):
        o, begun, first, due = self.o, time.time(), self.done, self.done
        while self.done < o.steps:
            data, ends = self.fight()
            act, judge, spread, moved = self.learn(data)
            var = data["goal"].var().item()
            known = 1 - (data["goal"] - data["worth"]).var().item() / var if var > 0 else 0.
            fights = max(1, ends[1:].sum())
            line = dict(decisions=self.done, seconds=round(time.time() - begun), won=round(ends[WON] / fights, 4), fell=round(ends[FELL] / fights, 4),
                        late=round(ends[LATE] / fights, 4), judge_knows=round(known, 3), spread=round(spread, 3), moved=round(moved, 4), teach=round(self.teaching(), 3))
            append(self.folder / "log.csv", line)
            if not math.isfinite(act + judge):
                raise SystemExit("The numbers broke. last.pt is from before that.")
            if self.done - due >= o.look or self.done >= o.steps:
                due = self.done
                result = measure(self.net, self.env.bosses, o.look_each, CHOOSE, o, self.device)
                mean = float(np.mean([r[0] for r in result.values()]) / o.look_each)
                for boss, r in result.items():
                    append(self.folder / "bosses.csv", dict(decisions=self.done, boss=boss, won=r[0], fell=r[1], late=r[2]))
                if mean > self.best:
                    self.best = mean
                    self.save("best.pt")
                self.save("last.pt", adam=self.adam.state_dict())
                weak = sorted(result, key=lambda b: result[b][0])[:4]
                print(f"{self.done:>12,} decisions  {(self.done - first) / (time.time() - begun):>8,.0f}/s  wins {mean:6.1%}  best {self.best:6.1%}  weakest: "
                      + ", ".join(f"{b} {result[b][0] / o.look_each:.0%}" for b in weak), flush=True)


def append(path, line):
    new = not path.exists()
    with open(path, "a", newline="") as file:
        writer = csv.DictWriter(file, line)
        if new:
            writer.writeheader()
        writer.writerow(line)


def same_view(state, env):
    if state["names"] != env.names:
        raise SystemExit("The view of the agent has changed since this net was trained. Train a new one.")


# ---- Measuring
def measure(net, bosses, each, seed, options, device):
    """The first fight of `each` travellers against every boss: won, fell, late. The first only, or short fights would count more often."""
    env = HeroEnv(each * len(bosses), bosses, options.weapons, seed, seconds=options.seconds, discount=options.discount, cores=options.cores)
    dice = torch.Generator(device).manual_seed(seed)
    ends = np.zeros(env.count, int)
    presses = np.zeros((env.count, 2), np.int32)
    while (ends == 0).any():
        open_ = np.flatnonzero(ends == 0)
        with torch.no_grad():
            moves, deeds = net.presses(torch.from_numpy(env.seen[open_]).to(device), torch.from_numpy(env.allowed[open_]).to(device).bool())
            presses[open_] = torch.stack([pick(moves, dice), pick(deeds, dice)], 1).cpu().numpy()
        env.step(presses)
        ends = np.where(ends == 0, env.ends, ends)
    return {boss: [int(((ends == end) & (env.tasks == i)).sum()) for end in (WON, FELL, LATE)] for i, boss in enumerate(bosses)}


def wilson(won, n):
    """The range that holds the true share of wins 95 times out of 100."""
    z, p = 1.96, won / n
    middle, half = p + z * z / (2 * n), z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return max(0., (middle - half) / (1 + z * z / n)), min(1., (middle + half) / (1 + z * z / n))


def report(options, folder):
    device = torch.device(options.device)
    state = torch.load(folder / "best.pt", map_location=device, weights_only=True)
    same_view(state, HeroEnv(1))
    net = Hero(**state["shape"]).to(device)
    net.load_state_dict(state["net"])
    for key in ("weapons", "seconds", "discount"):
        setattr(options, key, state["options"][key])
    result = measure(net, state["bosses"], options.each, REPORT, options, device)
    print(f"{'boss':<20} won   fell  late   95% range of wins   ({options.each} new fights each, net of {state['done']:,} decisions)")
    for boss, (won, fell, late) in result.items():
        low, high = wilson(won, options.each)
        print(f"{boss:<20} {won / options.each:>4.0%}  {fell / options.each:>4.0%}  {late / options.each:>4.0%}   {low:.0%} to {high:.0%}")
    print(f"{'all':<20} {np.mean([r[0] for r in result.values()]) / options.each:>4.0%}")


def words(text):
    return [word.strip() for word in text.split(",") if word.strip()]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("what", choices=["train", "measure"])
    parser.add_argument("name")
    a = parser.add_argument
    a("--bosses", type=words, default=[], help="names with commas. All, if you name none")
    a("--weapons", type=words, default=[], help="each fight takes one. The sword, if you name none")
    a("--steps", type=int, default=50_000_000, help="decisions of the whole run")
    a("--fights", type=int, default=1024, help="at the same time")
    a("--stretch", type=int, default=64, help="decisions of each fight between two rounds of learning")
    a("--passes", type=int, default=4)
    a("--batch", type=int, default=8192)
    a("--rate", type=float, default=5e-4)
    a("--discount", type=float, default=.995)
    a("--trace", type=float, default=.95)
    a("--clip", type=float, default=.2)
    a("--spread", type=float, default=.01, help="pay for trying different presses")
    a("--far", type=float, default=.03, help="stop a round when the net has moved this far")
    a("--width", type=int, default=256)
    a("--teach", type=float, default=.5, help="how much to copy the script at first. 0 learns alone")
    a("--teach-for", type=int, default=10_000_000, help="decisions until the script counts for nothing")
    a("--seconds", type=float, default=240)
    a("--late-starts", action="store_true", help="also start in the later parts of a fight")
    a("--look", type=int, default=2_000_000, help="decisions between two measurements")
    a("--look-each", type=int, default=32, help="fights for each boss in such a measurement")
    a("--each", type=int, default=200, help="fights for each boss in the final measurement")
    a("--seed", type=int, default=1)
    a("--cores", type=int, default=0, help="0 uses all")
    a("--device", default="cuda" if torch.cuda.is_available() else "cpu")
    a("--resume", action="store_true")
    options = parser.parse_args()
    folder = HOME / options.name
    if options.cores:
        torch.set_num_threads(options.cores)
    if options.what == "measure":
        return report(options, folder)
    if (folder / "log.csv").exists() and not options.resume:
        raise SystemExit(f"There is a run called {options.name}. Take another name, or go on with --resume.")
    folder.mkdir(parents=True, exist_ok=True)
    trainer = Trainer(options, folder)
    if options.fights < len(trainer.env.bosses):
        raise SystemExit("Use at least one fight for each boss.")
    if options.resume:
        trainer.resume()
    (folder / "options.json").write_text(json.dumps(vars(options), indent=1))
    trainer.run()


if __name__ == "__main__":
    main()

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
import contextlib
import csv
import ctypes
import json
import math
import os
import pathlib
import time
from concurrent.futures import ThreadPoolExecutor

# The helpers of PyTorch would spin while they wait for work, and take the cores from the fights. It must be set before PyTorch loads.
os.environ.setdefault("OMP_WAIT_POLICY", "PASSIVE")

import numpy as np
import torch
import torch.nn as nn
import torch.nn.functional as F

from hero_env import FELL, LATE, WON, HeroEnv

HOME = pathlib.Path(__file__).resolve().parent.parent / ".local" / "hero"
# Three groups of fights that never mix: to learn, to pick the best net, and to report.
CHOOSE, REPORT = 1_000_001, 2_000_003
# With --halves, how far the seed of the second half of the training fights is from the first.
SECOND = 3_000_000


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


def settle(device):
    """Waits until the card has done all that it was asked. The thread sleeps. A plain copy to the CPU would spin on a core instead."""
    if device.type == "cuda":
        done = torch.cuda.Event(blocking=True)
        done.record()
        done.synchronize()


def pin(array):
    """Lets the card read the memory of the game itself, without a copy in between. Without it, all still works."""
    try:
        return int(torch.cuda.cudart().cudaHostRegister(array.ctypes.data, array.nbytes, 0)) == 0
    except Exception:
        return False


def keep_memory():
    """Without a card, every batch takes the same large pieces of memory. Linux would take each one back at once and fill the next one with zeros.
    So it keeps them for the next batch. This changes no number. Elsewhere nothing happens."""
    keep = getattr(ctypes.CDLL(None), "mallopt", None) if os.name == "posix" else None
    if keep:
        # No piece gets its own mapping (M_MMAP_MAX), and freed memory stays here (M_TRIM_THRESHOLD).
        keep(-4, 0)
        keep(-1, 2 ** 31 - 1)


class Trainer:
    def __init__(self, options, folder):
        self.o, self.folder = options, folder
        self.device = torch.device(options.device)
        self.card = self.device.type == "cuda"
        if not self.card:
            keep_memory()
        torch.manual_seed(options.seed)
        self.dice = torch.Generator(self.device).manual_seed(options.seed)
        self.halves, self.ahead = getattr(options, "halves", False), getattr(options, "ahead", False)
        self.short, self.pinned = getattr(options, "short_floats", False), False
        if self.halves and options.fights < 2:
            raise SystemExit("Two halves need two fights.")
        sizes = [options.fights - options.fights // 2, options.fights // 2] if self.halves else [options.fights]
        self.envs = [HeroEnv(size, options.bosses, options.weapons, options.seed + SECOND * i, seconds=options.seconds,
                             late_starts=options.late_starts, discount=options.discount, cores=options.cores) for i, size in enumerate(sizes)]
        self.env, self.count = self.envs[0], options.fights
        # The place of each environment in a row of all fights.
        self.spans = [slice(sum(sizes[:i]), sum(sizes[:i + 1])) for i in range(len(sizes))]
        self.hand = ThreadPoolExecutor(1) if self.halves else None
        if self.card and getattr(options, "pin", False):
            self.pinned = all([pin(array) for env in self.envs for array in (env.seen, env.allowed)])
            print("The card reads the memory of the game." if self.pinned else "The memory of the game cannot be pinned here. It is copied.", flush=True)
        self.net = Hero(self.env.size, self.env.side, self.env.moves, self.env.deeds, len(self.env.bosses), options.width).to(self.device)
        self.adam = torch.optim.Adam(self.net.parameters(), options.rate, eps=1e-5, fused=True if getattr(options, "fused", False) else None)
        self.presses, self.worth = self.net.presses, self.net.worth
        if getattr(options, "compile", False):
            self.presses, self.worth = torch.compile(self.net.presses), torch.compile(self.net.worth)
        self.done, self.best = 0, -1.
        self.boss = torch.from_numpy(np.concatenate([env.tasks for env in self.envs])).to(self.device).long()
        self.room = self._room()

    def _room(self):
        """Where the numbers of one stretch stay on the card. It is used again for each stretch. The view has one row more: what came last."""
        rows, on = (self.o.stretch, self.count), dict(device=self.device)
        return dict(seen=torch.empty(rows[0] + 1, rows[1], self.env.size, **on), allowed=torch.empty(*rows, self.env.moves + self.env.deeds, dtype=torch.bool, **on),
                    move=torch.empty(rows, dtype=torch.long, **on), deed=torch.empty(rows, dtype=torch.long, **on), chance=torch.empty(rows, **on))

    def take(self, array):
        return torch.from_numpy(array).to(self.device)

    def fight(self):
        """One stretch of every fight, played by the net as it is now."""
        played = self._fight(self.net, self.teaching() > 0, self.room)
        self.done += self.o.stretch * self.count
        return played

    def _fight(self, net, teach, room):
        """The card gets a view, and answers with presses. All that can wait until the end of the stretch waits, and then goes in one piece.
        With two halves, one half fights while the card answers the other."""
        o, shape = self.o, (self.o.stretch, self.count)
        reward, ends, lessons = np.empty(shape, np.float32), np.empty(shape, np.int32), np.empty((*shape, 2), np.int32) if teach else None
        fought, cut = [None] * len(self.envs), []

        def ask(t, env, span):
            """What the net presses in each fight."""
            seen, allowed = room["seen"][t, span], room["allowed"][t, span]
            seen.copy_(torch.from_numpy(env.seen), non_blocking=self.pinned)
            allowed.copy_(torch.from_numpy(env.allowed), non_blocking=self.pinned)
            moves, deeds = net.presses(seen, allowed)
            move, deed = pick(moves, self.dice), pick(deeds, self.dice)
            for key, value in dict(move=move, deed=deed, chance=of(moves, move) + of(deeds, deed)).items():
                room[key][t, span] = value
            pressed = torch.stack([move, deed], 1)
            # The card works on its answer now, so the cores have time for the script.
            if teach:
                lessons[t, span] = env.script()
            settle(self.device)
            return pressed.cpu().numpy()

        def keep(t, i, env, span):
            """What came of the presses."""
            if fought[i]:
                fought[i].result()
            reward[t, span], ends[t, span] = env.reward, env.ends
            late = np.flatnonzero(env.ends == LATE)
            if len(late):
                cut.append((t, late + span.start, env.last[late]))

        with torch.no_grad():
            for t in range(o.stretch):
                for i, (env, span) in enumerate(zip(self.envs, self.spans)):
                    if t and self.halves:
                        keep(t - 1, i, env, span)
                    pressed = ask(t, env, span)
                    if self.halves:
                        fought[i] = self.hand.submit(env.step, pressed)
                    else:
                        env.step(pressed)
                        keep(t, i, env, span)
            for i, (env, span) in enumerate(zip(self.envs, self.spans)):
                if self.halves:
                    keep(o.stretch - 1, i, env, span)
                room["seen"][-1, span] = self.take(env.seen)
            # The judge has not learned since the first row, so it can say all at once what each view was worth.
            views, boss = room["seen"].flatten(0, 1), self.boss.repeat(o.stretch + 1)
            # A core likes parts that stay near it, and the card likes big ones.
            part = max(1, (8192 if self.card else 1024) // self.count) * self.count
            worth = torch.cat([net.worth(*rows) for rows in zip(views.split(part), boss.split(part))]).view(o.stretch + 1, self.count)
            data = dict(room, seen=room["seen"][:-1], worth=worth[:-1], reward=self.take(reward), ended=self.take(ends != 0))
            after = torch.zeros_like(data["worth"])
            for t, late, last in cut:
                late = self.take(late)
                after[t, late] = net.worth(self.take(last), self.boss[late])
            data["after"] = torch.where(data["ended"], after, worth[1:])
            data["better"] = advantages(data["reward"], data["worth"], data["after"], data["ended"], o.discount, o.trace)
            data["goal"] = data["better"] + data["worth"]
            data["boss"] = boss[:-self.count].view(shape)
            if teach:
                lesson = self.take(lessons).long()
                # The script may ask for a press that does nothing now. The game takes that as no press.
                works = room["allowed"][:, :, self.env.moves:].gather(2, lesson[:, :, 1:])[:, :, 0]
                data.update(shown_move=lesson[:, :, 0], shown_deed=lesson[:, :, 1] * works)
        return {key: value.reshape(-1, *value.shape[2:]) for key, value in data.items()}, np.bincount(ends.ravel(), minlength=4)

    def stretches(self):
        """The stretches to learn from, one after the other. With --ahead, the next one is fought while the net learns.
        The net that fights is then one round older than the one that learns. Its chances are kept with its presses, so the sums of PPO hold."""
        if not self.ahead:
            while self.done < self.o.steps:
                yield self.fight()
            return
        size, rooms = self.o.stretch * self.count, [self.room, self._room()]
        old = Hero(**self.net.shape).to(self.device)
        lane = torch.cuda.Stream(self.device) if self.card else None

        def begin(room):
            old.load_state_dict(self.net.state_dict())
            settle(self.device)
            return helper.submit(fight, self.teaching() > 0, room)

        def fight(teach, room):
            # The card can do two things at once only in two lanes.
            with torch.cuda.stream(lane) if self.card else contextlib.nullcontext():
                played = self._fight(old, teach, room)
                settle(self.device)
                return played

        with ThreadPoolExecutor(1) as helper:
            coming = begin(rooms[0])
            while coming:
                played = coming.result()
                self.done += size
                rooms.reverse()
                coming = begin(rooms[0]) if self.done < self.o.steps else None
                yield played

    def teaching(self):
        """How much the script still counts. It fades to nothing, so the net can become better than the script."""
        return self.o.teach * max(0., 1 - self.done / max(1, self.o.teach_for)) if self.o.teach > 0 else 0.

    def learn(self, data):
        o, teach = self.o, self.teaching()
        for group in self.adam.param_groups:
            group["lr"] = o.rate * max(.05, 1 - self.done / o.steps)
        # Only what the sums below need travels into each batch.
        needs = ["seen", "allowed", "boss", "move", "deed", "chance", "better", "goal"] + (["shown_move", "shown_deed"] if teach > 0 and "shown_move" in data else [])
        data, sums = {key: data[key] for key in needs}, []
        short = lambda: torch.autocast(self.device.type, torch.bfloat16, enabled=self.short)
        for _ in range(o.passes):
            for part in torch.randperm(len(data["seen"]), device=self.device).split(o.batch):
                d = {key: value[part] for key, value in data.items()}
                with short():
                    moves, deeds = self.presses(d["seen"], d["allowed"])
                    worth = self.worth(d["seen"], d["boss"])
                change = of(moves, d["move"]) + of(deeds, d["deed"]) - d["chance"]
                ratio = change.exp()
                better = (d["better"] - d["better"].mean()) / (d["better"].std() + 1e-8)
                act = -torch.min(ratio * better, ratio.clamp(1 - o.clip, 1 + o.clip) * better).mean()
                judge = .5 * (worth.float() - d["goal"]).square().mean()
                spread = -((moves.exp() * moves).sum(1) + (deeds.exp() * deeds).sum(1)).mean()
                loss = act + judge - o.spread * spread
                if "shown_move" in d:
                    loss = loss - teach * (of(moves, d["shown_move"]) + of(deeds, d["shown_deed"])).mean()
                self.adam.zero_grad()
                loss.backward()
                # The player and the judge share nothing, so a big step of one must not shrink the other.
                nn.utils.clip_grad_norm_(self.net.player.parameters(), .5)
                nn.utils.clip_grad_norm_(self.net.judge.parameters(), .5)
                self.adam.step()
                with torch.no_grad():
                    sums.append(torch.stack([act, judge, spread, (ratio - 1 - change).mean()]))
            # The card is asked once for each pass. Each question makes it and this thread wait for each other.
            settle(self.device)
            # The net has moved too far from the one that fought. These fights teach it nothing true any more.
            if sums[-1][3].item() > o.far:
                break
        sums = torch.stack(sums).cpu().numpy().astype(float)
        return sums.sum(0) / len(sums)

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
        # The saved state also holds the form of Adam it was made with. What this run asks for counts, and only the fused form counts its steps on the card.
        for group in state["adam"]["param_groups"]:
            group["fused"] = self.adam.defaults["fused"]
        for kept in state["adam"]["state"].values():
            kept["step"] = kept["step"].cpu()
        self.adam.load_state_dict(state["adam"])
        self.done, self.best = state["done"], state["best"]
        # New fights, not the first ones again.
        for i, env in enumerate(self.envs):
            env.reset(self.o.seed + self.done % 1_000_000 + SECOND * i)
        self.dice.manual_seed(self.o.seed + self.done)

    def run(self):
        o, begun, first, due = self.o, time.time(), self.done, self.done
        for data, ends in self.stretches():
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
    env = HeroEnv(each * len(bosses), bosses, options.weapons, seed, seconds=options.seconds, discount=options.discount, cores=options.cores, once=True)
    dice = torch.Generator(device).manual_seed(seed)
    presses = np.zeros((env.count, 2), np.int32)
    while len(open_ := np.flatnonzero(env.ends == 0)):
        with torch.no_grad():
            moves, deeds = net.presses(torch.from_numpy(env.seen[open_]).to(device), torch.from_numpy(env.allowed[open_]).to(device).bool())
            pressed = torch.stack([pick(moves, dice), pick(deeds, dice)], 1)
            settle(device)
            presses[open_] = pressed.cpu().numpy()
        env.step(presses)
    return {boss: [int(((env.ends == end) & (env.tasks == i)).sum()) for end in (WON, FELL, LATE)] for i, boss in enumerate(bosses)}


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
    # Faster ways. All but --pin learn another net for the same seed.
    a("--ahead", action="store_true", help="fight the next stretch while the net learns. The net that fights is one round older")
    a("--halves", action="store_true", help="one half of the fights goes on while the card answers the other")
    a("--fused", action="store_true", help="the fused form of Adam, with other rounding")
    a("--short-floats", action="store_true", help="learn with 16-bit numbers where PyTorch thinks it safe")
    a("--compile", action="store_true", help="let PyTorch compile the net for learning")
    a("--pin", action="store_true", help="let the card read the memory of the game itself")
    options = parser.parse_args()
    folder = HOME / options.name
    if options.cores:
        torch.set_num_threads(options.cores)
    if options.device.startswith("cuda"):
        torch.set_num_threads(1)  # The card does the arithmetic. The cores are for the fights.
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

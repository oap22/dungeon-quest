"""Many Dungeon Quest boss fights at once, for an agent that plays the traveller.

The fights run in the C# rules of the game. This file only hands the numbers over. Build the rules first:

    dotnet build checks -c Release
    pip install numpy pythonnet
    python tools/hero_env.py            # measures the script and random presses

Use:

    env = HeroEnv(256, bosses=["Aldren"], seed=1)
    seen = env.reset()
    seen, reward, won, fell, late = env.step(actions)   # actions: (256, 2), a move of 9 and a deed of 6

`seen`, `reward` and the other arrays are the memory of the game itself. The next step writes over them, so copy what you keep.
A fight that ends starts again at once. `seen` is then the first view of the new fight, and `env.last[i]` the last view of the old one.
`late` means that the time ran out. The fight was not over, so a learner must add its own estimate of `env.last[i]` there.
"""
import argparse
import ctypes
import os
import pathlib
import time

import numpy as np

BUILT = pathlib.Path(__file__).resolve().parent.parent / "checks" / "bin" / "Release" / "net8.0"
WON, FELL, LATE = 1, 2, 3


def _rules():
    if not (BUILT / "Checks.dll").exists():
        raise FileNotFoundError("Build the rules first: dotnet build checks -c Release")
    # .NET then compiles busy code once more with what it saw at the first try. That is slower for seconds and faster for hours. The numbers stay the same.
    os.environ.setdefault("DOTNET_TieredCompilation", "1")
    # It may do so at once. By default it waits until no new code has run for a while, and in a fight there is new code for minutes.
    os.environ.setdefault("DOTNET_TC_CallCountingDelayMs", "0")
    from pythonnet import load
    try:
        load("coreclr", runtime_config=str(BUILT / "Checks.runtimeconfig.json"))
    except RuntimeError as error:
        if "already" not in str(error):
            raise
    import clr
    clr.AddReference(str(BUILT / "Checks.dll"))
    from Training import HeroBatch
    return HeroBatch


class HeroEnv:
    def __init__(self, count, bosses=(), weapons=(), seed=0, repeat=4, seconds=240.0, potions=1, late_starts=False, discount=0.995, cores=0, once=False):
        """bosses: names, none for all of them. weapons: each fight takes one, none for the sword.
        repeat: frames for one decision. discount: that of the learner. cores: 0 uses all.
        once: a fight that ended stays over and costs nothing more. `ends` keeps how it went."""
        rules = _rules()
        from System import Array, String  # Only there once the rules are loaded.
        self.count = count
        self.bosses = list(bosses) or list(rules.BossNames())
        self.names = list(rules.SightNames())
        self.moves, self.deeds, self.size, self.side = rules.Moves, rules.Deeds, rules.SightSize, rules.GridSide
        self._batch = rules(count, seed, Array[String](list(bosses)), Array[String](list(weapons)), repeat, float(seconds), potions, late_starts, float(discount), cores)
        self._batch.Once = once
        self.seen = self._view("seen", ctypes.c_float, self.size)
        self.last = self._view("last", ctypes.c_float, self.size)
        self.reward = self._view("reward", ctypes.c_float)
        self.ends = self._view("ends", ctypes.c_int32)
        # The boss of each fight, a place in `bosses`. The fights take them in turn and keep them, so use at least one fight for each.
        self.tasks = self._view("tasks", ctypes.c_int32)
        # Of the fight that the last action went to: the frames so far, and how much of the boss is gone.
        self.frames = self._view("frames", ctypes.c_int32)
        self.progress = self._view("progress", ctypes.c_float)
        # 1 for each press that does something now: first the moves, then the deeds.
        self.allowed = self._view("allowed", ctypes.c_uint8, self.moves + self.deeds)
        self._actions = self._view("actions", ctypes.c_int32, 2)
        self._script = self._view("script", ctypes.c_int32, 2)

    def _view(self, name, kind, width=None):
        size = self.count * (width or 1)
        memory = (kind * size).from_address(self._batch.Address(name))
        memory.owner = self._batch  # An array that outlives this object must keep the fights alive.
        array = np.ctypeslib.as_array(memory)
        return array if width is None else array.reshape(self.count, width)

    def reset(self, seed=0):
        self._batch.Reset(seed)
        return self.seen

    def step(self, actions):
        self._actions[:] = actions
        self._batch.Step()
        return self.seen, self.reward, self.ends == WON, self.ends == FELL, self.ends == LATE

    def script(self):
        """What the careful scripted player would press now. It reads exact warnings: a teacher, not a fair rival."""
        self._batch.Script()
        return self._script


def measure(player, each, seconds, seed=1):
    """The first `each` fights of every boss: won, fell, late."""
    result = {}
    for boss in HeroEnv(1).bosses:
        env = HeroEnv(each, [boss], seed=seed, seconds=seconds, once=True)
        while (env.ends == 0).any():
            env.step(player(env))
        result[boss] = [(env.ends == end).sum() for end in (WON, FELL, LATE)]
    return result


def main():
    parser = argparse.ArgumentParser(description="How the script and random presses do against each boss, and how fast the fights run.")
    parser.add_argument("--fights", type=int, default=16)
    parser.add_argument("--seconds", type=float, default=240)
    options = parser.parse_args()
    dice = np.random.default_rng(1)
    press = lambda env: np.stack([dice.integers(env.moves, size=env.count), dice.integers(env.deeds, size=env.count)], 1)
    script = measure(lambda env: env.script(), options.fights, options.seconds)
    wild = measure(press, options.fights, options.seconds)
    print(f"{'boss':<20} script won/fell/late   random won/fell/late")
    for boss in script:
        print(f"{boss:<20} {'/'.join(map(str, script[boss])):<22} {'/'.join(map(str, wild[boss]))}")
    env = HeroEnv(512)
    steps, begun = 0, time.perf_counter()
    while time.perf_counter() - begun < 5:
        env.step(press(env))
        steps += env.count
    print(f"{steps / (time.perf_counter() - begun):,.0f} decisions a second, all bosses, {env.size} numbers each")


if __name__ == "__main__":
    main()

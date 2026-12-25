"""The arithmetic of tools/train_hero.py. It needs PyTorch. Only one check needs the built rules."""
import pathlib
import tempfile
import types
import unittest
from unittest import mock

try:
    import torch
    import numpy as np
except ImportError:
    raise unittest.SkipTest("needs PyTorch and NumPy")

import hero_env
import train_hero
from train_hero import Hero, Trainer, advantages, of, pick, wilson

torch.set_num_threads(1)  # The nets here are tiny. Helpers would only wait for each other.
SIDE, FACTS = 17, 10
SIZE = FACTS + 2 * SIDE * SIDE


class Pretend:
    """Stands in for the fights. What comes next depends on the seed and on the presses."""
    side, moves, deeds, size = SIDE, 9, 6, SIZE

    def __init__(self, count, bosses=(), weapons=(), seed=0, **_):
        self.count, self.bosses, self.names = count, ["one", "two", "three"], ["n"] * SIZE
        self.tasks = np.arange(count, dtype=np.int32) % 3
        self.seen, self.last = np.empty((count, SIZE), np.float32), np.empty((count, SIZE), np.float32)
        self.allowed = np.empty((count, 15), np.uint8)
        self.reward, self.ends = np.zeros(count, np.float32), np.zeros(count, np.int32)
        self.past = []
        self.reset(seed)

    def reset(self, seed=0):
        self.dice, self.scripted = np.random.default_rng(seed), np.random.default_rng(seed + 1)
        self.show()

    def show(self):
        self.seen[:] = self.dice.random(self.seen.shape)
        self.allowed[:] = self.dice.random(self.allowed.shape) < .7
        self.allowed[:, [0, 9]] = 1

    def step(self, presses):
        self.last[:] = self.dice.random(self.last.shape)
        self.reward[:] = self.dice.random(self.count) + presses.sum(1) / 10
        self.ends[:] = self.dice.choice(4, self.count, p=[.6, .1, .1, .2])
        self.past.append((self.reward.copy(), self.ends.copy(), self.last.copy()))
        self.show()

    def script(self):
        return np.stack([self.scripted.integers(9, size=self.count), self.scripted.integers(6, size=self.count)], 1).astype(np.int32)


def trainer(**more):
    options = dict(bosses=[], weapons=[], steps=480, fights=12, stretch=8, passes=2, batch=32, rate=5e-3, discount=.9, trace=.8, clip=.2, spread=.01, far=1e9,
                   width=16, teach=.5, teach_for=400, seconds=9, late_starts=False, seed=3, cores=1, device="cpu")
    with mock.patch.object(train_hero, "HeroEnv", Pretend):
        return Trainer(types.SimpleNamespace(**{**options, **more}), pathlib.Path(tempfile.gettempdir()))


def one_by_one(t):
    """The plain way to play a stretch: everything is asked at once and for each decision."""
    env, net, rows = t.env, t.net, []
    get = lambda array: torch.from_numpy(array.copy())
    with torch.no_grad():
        for _ in range(t.o.stretch):
            seen, allowed = get(env.seen), get(env.allowed).bool()
            moves, deeds = net.presses(seen, allowed)
            move, deed = pick(moves, t.dice), pick(deeds, t.dice)
            lesson = get(env.script()).long()
            row = dict(seen=seen, allowed=allowed, move=move, deed=deed, chance=of(moves, move) + of(deeds, deed), worth=net.worth(seen, t.boss),
                       shown_move=lesson[:, 0], shown_deed=lesson[:, 1] * allowed[:, 9:].gather(1, lesson[:, 1:])[:, 0], boss=t.boss)
            env.step(torch.stack([move, deed], 1).numpy())
            late = torch.from_numpy(env.ends == 3)
            row.update(reward=get(env.reward), ended=get(env.ends != 0), after=torch.where(late, net.worth(get(env.last), t.boss), torch.zeros(())))
            rows.append(row)
        data = {key: torch.stack([row[key] for row in rows]) for key in rows[0]}
        following = torch.cat([data["worth"][1:], net.worth(get(env.seen), t.boss)[None]])
    data["after"] = torch.where(data["ended"], data["after"], following)
    data["better"] = advantages(data["reward"], data["worth"], data["after"], data["ended"], t.o.discount, t.o.trace)
    data["goal"] = data["better"] + data["worth"]
    return {key: value.flatten(0, 1) for key, value in data.items()}


class TrainHeroTests(unittest.TestCase):
    def test_advantages_by_hand(self):
        # One fight that is won at the second step. The third step belongs to the next fight.
        reward = torch.tensor([[0.], [1.], [.5]])
        worth = torch.tensor([[.2], [.4], [.1]])
        after = torch.tensor([[.4], [0.], [.3]])
        ended = torch.tensor([[False], [True], [False]])
        better = advantages(reward, worth, after, ended, .9, .5)
        last = .5 + .9 * .3 - .1
        second = 1 - .4
        first = .9 * .4 - .2 + .9 * .5 * second
        self.assertTrue(torch.allclose(better[:, 0], torch.tensor([first, second, last])))

    def test_time_out_keeps_its_worth(self):
        one = lambda after: advantages(torch.zeros(1, 1), torch.zeros(1, 1), torch.tensor([[after]]), torch.tensor([[True]]), .9, .95).item()
        self.assertEqual(one(0.), 0)
        self.assertAlmostEqual(one(.5), .45, places=6)

    def test_never_picks_a_dead_press(self):
        torch.manual_seed(0)
        net, dice = Hero(2 * 17 * 17 + 10, 17, 9, 6, 3, 32), torch.Generator().manual_seed(0)
        seen, allowed = torch.rand(4000, 2 * 17 * 17 + 10), torch.ones(4000, 15, dtype=torch.bool)
        allowed[:, 10:14] = False
        moves, deeds = net.presses(seen, allowed)
        deed = pick(deeds, dice)
        self.assertEqual(set(deed.tolist()), {0, 5})
        self.assertTrue(torch.isfinite(of(deeds, deed)).all())
        self.assertEqual(len(set(pick(moves, dice).tolist())), 9)
        self.assertEqual(net.worth(seen, torch.zeros(4000, dtype=torch.long)).shape, (4000,))

    def test_draws_follow_the_chances(self):
        chances = torch.tensor([.7, .2, .1]).log().expand(60000, 3)
        share = torch.bincount(pick(chances, torch.Generator().manual_seed(1)), minlength=3) / 60000
        self.assertTrue(torch.allclose(share, torch.tensor([.7, .2, .1]), atol=.01))

    def test_range(self):
        low, high = wilson(50, 100)
        self.assertAlmostEqual(low, .404, places=3)
        self.assertAlmostEqual(high, .596, places=3)

    def test_a_stretch_is_what_the_plain_way_gives(self):
        new, old = trainer(), trainer()
        for _ in range(2):  # The second stretch goes into the same memory.
            data, ends = new.fight()
            plain = one_by_one(old)
            self.assertEqual(set(data), set(plain))
            self.assertEqual(ends.sum(), 96)
            self.assertGreater(ends[3], 0)
            for key in plain:
                self.assertEqual(data[key].shape, plain[key].shape, key)
                self.assertTrue(torch.allclose(data[key].float(), plain[key].float(), atol=1e-6), key)

    def test_faster_orders_keep_the_books(self):
        """With --ahead and --halves each decision still has its own view, chance and reward, and the same seed learns the same."""
        for more in (dict(ahead=True), dict(halves=True), dict(ahead=True, halves=True)):
            weights = []
            for _ in range(2):
                t = trainer(**more)
                done = []
                for data, ends in t.stretches():
                    done.append(t.done)
                    self.assertEqual(ends.sum(), 96)
                    if len(done) == 1:
                        # Nothing was learned before the first stretch, so the net of today must agree with what is written down.
                        with torch.no_grad():
                            moves, deeds = t.net.presses(data["seen"], data["allowed"])
                            self.assertTrue(torch.allclose(of(moves, data["move"]) + of(deeds, data["deed"]), data["chance"], atol=1e-5))
                            self.assertTrue(torch.allclose(t.net.worth(data["seen"], data["boss"]), data["worth"], atol=1e-5))
                    t.learn(data)
                self.assertEqual(done, [96, 192, 288, 384, 480])
                weights.append(torch.cat([p.detach().flatten() for p in t.net.parameters()]))
            self.assertTrue(torch.equal(*weights), more)

    def test_halves_put_each_reward_and_each_cut_at_its_own_fight(self):
        t = trainer(halves=True)
        data = {key: value.unflatten(0, (8, 12)) for key, value in t.fight()[0].items()}
        reward, ends, last = (torch.from_numpy(np.concatenate([np.stack([step[i] for step in env.past]) for env in t.envs], 1)) for i in range(3))
        self.assertTrue(torch.equal(data["reward"], reward) and torch.equal(data["ended"], ends != 0))
        late = ends == 3
        self.assertTrue(late[:, t.spans[0]].any() and late[:, t.spans[1]].any())
        with torch.no_grad():
            self.assertTrue(torch.allclose(data["after"][late], t.net.worth(last[late], data["boss"][late]), atol=1e-5))

    def test_other_arithmetic_learns_nearly_the_same(self):
        weights = []
        for more in ({}, dict(fused=True), dict(short_floats=True), dict(pin=True)):
            t = trainer(**more)
            sums = t.learn(t.fight()[0])
            self.assertTrue(np.isfinite(sums).all() and sums.shape == (4,))
            weights.append(torch.cat([p.detach().flatten() for p in t.net.parameters()]))
        self.assertTrue(torch.allclose(weights[0], weights[1], atol=1e-4))
        self.assertLess((weights[0] - weights[2]).abs().mean(), 2e-3)
        self.assertTrue(torch.equal(weights[0], weights[3]))

    def test_a_resumed_run_uses_the_form_of_adam_it_asks_for(self):
        for first, then in ((False, True), (True, False)):
            with tempfile.TemporaryDirectory() as folder:
                old, new = trainer(fused=first), trainer(fused=then)
                old.folder = new.folder = pathlib.Path(folder)
                old.learn(old.fight()[0])
                old.save("last.pt", adam=old.adam.state_dict())
                new.resume()
            self.assertEqual(bool(new.adam.param_groups[0]["fused"]), then)
            for a, b in zip(old.net.parameters(), new.net.parameters()):
                for key in ("step", "exp_avg", "exp_avg_sq"):
                    self.assertTrue(torch.equal(old.adam.state[a][key], new.adam.state[b][key]))
            self.assertTrue(np.isfinite(new.learn(new.fight()[0])).all())

    @unittest.skipUnless((hero_env.BUILT / "Checks.dll").exists(), "needs the built rules")
    def test_a_finished_fight_rests(self):
        """The first fights end the same way with and without the fights that would follow them."""
        many = [hero_env.HeroEnv(12, ["Aldren", "Sentinel"], seed=4, seconds=20, cores=2, once=once) for once in (False, True)]
        ends, frames, dice = np.zeros(12, int), np.zeros(12, int), np.random.default_rng(1)
        while (ends == 0).any():
            presses = np.stack([dice.integers(9, size=12), dice.integers(6, size=12)], 1)
            for env in many:
                env.step(presses)
            frames = np.where(ends == 0, many[0].frames, frames)
            ends = np.where(ends == 0, many[0].ends, ends)
            self.assertTrue((many[1].ends == ends).all() and (many[1].frames == frames).all())
        view = many[1].seen.copy()
        many[1].step(presses)
        many[1].script()
        self.assertTrue((many[1].seen == view).all() and (many[1].ends == ends).all())
        many[1].reset(4)
        self.assertTrue((many[1].ends == 0).all())


if __name__ == "__main__":
    unittest.main()

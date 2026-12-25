"""The arithmetic of tools/train_hero.py. It needs PyTorch but no fights."""
import unittest

try:
    import torch
    import numpy  # noqa: F401
except ImportError:
    raise unittest.SkipTest("needs PyTorch and NumPy")

from train_hero import Hero, advantages, of, pick, wilson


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


if __name__ == "__main__":
    unittest.main()

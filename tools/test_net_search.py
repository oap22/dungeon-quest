"""The two tests of the search, with made-up results in place of fights."""
import unittest
import net_search as ns


def recipe(rate): return dict(ns.FIRST, Rate=rate)


class EarlyDrop(unittest.TestCase):
    def setUp(self):
        self.runs = []
        self.worth = {}

    def run_(self, recipes, seeds):
        self.runs += [(ns.name_of(r), s) for r in recipes for s in seeds]
        return {(ns.name_of(r), boss, s): (1 + self.worth.get(ns.name_of(r), 0), None, 0, .001, 1, None) for r in recipes for boss in ns.BOSSES for s in seeds}

    def test_first(self):
        picked = [recipe(k / 100) for k in range(1, 11)]
        self.worth = {ns.name_of(r): r["Rate"] - .055 for r in picked}
        good, rows = ns.first_test(self.run_, ns.FIRST, picked, [1, 2, 3])
        self.assertEqual([r["Rate"] for r in good], [.1, .09, .08])
        self.assertEqual(len(rows), 10)
        # The best recipe meets every seed, and fewer others go on each time.
        self.assertEqual([sum(s == seed for _, s in self.runs) for seed in (1, 2, 3)], [11, 1 + ns.KEEP[0], 1 + ns.KEEP[1]])

    def test_none_ahead(self):
        picked = [recipe(k / 100) for k in range(1, 11)]
        self.worth = {ns.name_of(r): -.1 for r in picked}
        self.assertEqual(ns.first_test(self.run_, ns.FIRST, picked, [1, 2, 3])[0], [])

    def test_second(self):
        up, down = recipe(.01), recipe(.02)
        self.worth = {ns.name_of(up): .1, ns.name_of(down): -.1}
        results, stay, rows = ns.second_test(self.run_, ns.FIRST, [down, up], list(range(8)))
        self.assertEqual((stay, len(rows), len(self.runs)), ([up], 1, 3 * 4 + 2 * 4))
        self.runs = []
        results, stay, rows = ns.second_test(self.run_, ns.FIRST, [down], list(range(8)))
        self.assertEqual((stay, len(self.runs)), ([], 2 * 4))


if __name__ == "__main__":
    unittest.main()

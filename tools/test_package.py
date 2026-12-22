"""Verify selection with a second fixture section and no campaign spoilers."""

from pathlib import Path
import tempfile
import unittest
from package import stage


class SectionTests(unittest.TestCase):
    def test_prefix(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            game = root / "source"
            chapters = game / "chapters"
            for key in ("01", "02"):
                section = chapters / key
                section.mkdir(parents=True)
                for name in ("Room.tscn", "Rules.cs", "art.png"):
                    (section / name).write_text(key)
            (game / "common.cs").touch()
            (chapters / "order.txt").write_text("01\n02\n")
            stage(game, root / "first", 1)
            stage(game, root / "both", 2)
            self.assertFalse((root / "first/chapters/02").exists())
            self.assertEqual((root / "first/chapters/order.txt").read_text(), "01\n")
            self.assertTrue((root / "both/common.cs").exists())
            for file in chapters.rglob("*"):
                if file.is_file():
                    self.assertEqual((root / "both" / file.relative_to(game)).read_bytes(), file.read_bytes())
            for invalid in (0, 3):
                with self.assertRaises(ValueError):
                    stage(game, root / "invalid", invalid)
            (chapters / "order.txt").write_text("01\n03\n")
            with self.assertRaises(ValueError):
                stage(game, root / "invalid")

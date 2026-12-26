import importlib.util
import tempfile
import unittest
from pathlib import Path

MODULE_PATH = Path(__file__).resolve().parents[1] / "tools" / "ugcs.py"
SPEC = importlib.util.spec_from_file_location("ugcs", MODULE_PATH)
ugcs = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(ugcs)


class UgcsToolTests(unittest.TestCase):
    def test_rejects_invalid_game_id(self):
        with tempfile.TemporaryDirectory() as directory:
            with self.assertRaises(ValueError):
                ugcs.create_game(Path(directory), "../escape", "Bad")

    def test_creates_game_documents(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            created = ugcs.create_game(root, "demo-game", "Demo Game")
            self.assertEqual(len(created), 3)
            self.assertTrue((root / "Games/demo-game/GAME_DESIGN.md").is_file())

    def test_does_not_overwrite_existing_game(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            ugcs.create_game(root, "demo-game", "Demo Game")
            with self.assertRaises(FileExistsError):
                ugcs.create_game(root, "demo-game", "Replacement")


if __name__ == "__main__":
    unittest.main()

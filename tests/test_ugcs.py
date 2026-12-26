import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
MODULE_PATH = ROOT / "tools" / "ugcs.py"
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
            self.assertEqual(len(created), 4)
            self.assertTrue((root / "Games/demo-game/GAME_DESIGN.md").is_file())
            manifest = json.loads((root / "Games/demo-game/manifest.json").read_text(encoding="utf-8"))
            self.assertEqual(manifest["projectId"], "demo-game")
            self.assertEqual(manifest["targetPlatforms"], ["android"])
            self.assertEqual(manifest["schemaVersion"], 1)

    def test_does_not_overwrite_existing_game(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            ugcs.create_game(root, "demo-game", "Demo Game")
            with self.assertRaises(FileExistsError):
                ugcs.create_game(root, "demo-game", "Replacement")

    def test_all_json_schemas_are_valid_json_and_versioned(self):
        schema_dir = ROOT / "schemas"
        schemas = sorted(schema_dir.glob("*.schema.json"))
        self.assertGreaterEqual(len(schemas), 3)
        for path in schemas:
            with self.subTest(schema=path.name):
                schema = json.loads(path.read_text(encoding="utf-8"))
                self.assertEqual(schema.get("$schema"), "https://json-schema.org/draft/2020-12/schema")
                self.assertEqual(schema.get("type"), "object")
                self.assertIn("schemaVersion", schema.get("properties", {}))

    def test_repository_validator_accepts_current_tree(self):
        self.assertEqual(ugcs.validate(ROOT), [])


if __name__ == "__main__":
    unittest.main()

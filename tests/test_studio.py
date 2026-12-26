import unittest
from html.parser import HTMLParser
from pathlib import Path


class StudioMarkup(HTMLParser):
    def __init__(self):
        super().__init__()
        self.ids = set()
        self.scripts = 0
        self.title_seen = False
        self.lang = None
        self.direction = None

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if "id" in attrs:
            self.ids.add(attrs["id"])
        if tag == "script":
            self.scripts += 1
        if tag == "html":
            self.lang = attrs.get("lang")
            self.direction = attrs.get("dir")

    def handle_data(self, data):
        if "UNIVERSAL GAME CREATOR STUDIO" in data:
            self.title_seen = True


class TestStudioInterface(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.path = Path(__file__).resolve().parents[1] / "studio" / "index.html"
        cls.source = cls.path.read_text(encoding="utf-8")
        cls.parser = StudioMarkup()
        cls.parser.feed(cls.source)

    def test_arabic_rtl_document(self):
        self.assertEqual(self.parser.lang, "ar")
        self.assertEqual(self.parser.direction, "rtl")

    def test_project_creation_controls_exist(self):
        for element_id in ("title", "kind", "platform", "engine", "create",
                           "projects", "count", "exportAll"):
            self.assertIn(element_id, self.parser.ids)

    def test_vehicle_and_mobile_settings_controls_exist(self):
        for element_id in ("vehicle", "bodyColor", "roofColor", "stripe",
                           "steering", "camera", "quality", "sensitivity",
                           "downloadVehicle", "downloadSettings"):
            self.assertIn(element_id, self.parser.ids)

    def test_local_persistence_and_json_export_are_present(self):
        self.assertIn("localStorage", self.source)
        self.assertIn("application/json", self.source)
        self.assertIn("URL.createObjectURL", self.source)

    def test_no_external_script_dependency(self):
        self.assertEqual(self.parser.scripts, 1)
        self.assertNotIn("https://", self.source)


if __name__ == "__main__":
    unittest.main()

    def test_project_manifest_export_uses_schema_field_names(self):
        self.assertIn("projectId,displayName:title", self.source)
        self.assertIn("targetPlatforms:platformMap[platform]", self.source)
        self.assertIn("createdUtc:new Date().toISOString()", self.source)
        self.assertIn("projects:read().map(p=>p.manifest", self.source)
        self.assertNotIn("projects:read()});", self.source)

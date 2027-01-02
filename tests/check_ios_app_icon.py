import importlib.util
import json
from pathlib import Path
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("repair", ROOT / "scripts/repair_ios_app_icon.py")
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
SOURCE = ROOT / "Unity/Assets/POBUMO/Branding/AppIcon.png"


class IOSAppIconTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.export = Path(self.temp.name)
        self.catalog = self.export / "Unity-iPhone/Images.xcassets/AppIcon.appiconset"
        self.catalog.mkdir(parents=True)
        self.contents = self.catalog / "Contents.json"
        self.original = {
            "images": [
                {"filename": "Icon-iPhone-120.png", "idiom": "iphone", "scale": "2x", "size": "60x60"},
                {"filename": "Icon-iPhone-180.png", "idiom": "iphone", "scale": "3x", "size": "60x60"},
            ],
            "info": {"author": "xcode", "version": 1},
            "properties": {"pre-rendered": False},
        }
        self.write(self.original)

    def tearDown(self):
        self.temp.cleanup()

    def write(self, doc):
        self.contents.write_text(json.dumps(doc))

    def test_rejected_catalog_fails_then_repair_preserves_slots_and_is_idempotent(self):
        with self.assertRaises(ValueError):
            module.repair(self.export, SOURCE, check=True)
        module.repair(self.export, SOURCE)
        fixed = json.loads(self.contents.read_text())
        self.assertEqual(fixed["images"], self.original["images"] + [module.ANY])
        self.assertEqual(fixed["properties"], self.original["properties"])
        self.assertEqual(fixed["info"], self.original["info"])
        self.assertEqual((self.catalog / module.PNG_NAME).read_bytes(), SOURCE.read_bytes())
        before = self.contents.read_bytes()
        module.repair(self.export, SOURCE)
        self.assertEqual(self.contents.read_bytes(), before)
        module.repair(self.export, SOURCE, check=True)

    def test_duplicate_any_slots_replaced_but_dark_variant_kept(self):
        dark = {**module.ANY, "filename": "dark.png", "appearances": [{"appearance": "luminosity", "value": "dark"}]}
        self.original["images"] += [module.ANY, module.ANY, dark]
        self.write(self.original)
        module.repair(self.export, SOURCE)
        images = json.loads(self.contents.read_text())["images"]
        self.assertIn(dark, images)
        self.assertEqual([i for i in images if module.any_slot(i)], [module.ANY])

    def test_invalid_png_leaves_catalog_unchanged(self):
        bad = self.export / "bad.png"
        bad.write_bytes(SOURCE.read_bytes()[:29])
        before = self.contents.read_bytes()
        with self.assertRaises(ValueError):
            module.repair(self.export, bad)
        self.assertEqual(self.contents.read_bytes(), before)

    def test_postprocess_gate_scoped_to_ios_and_nonzero_is_fatal(self):
        text = (ROOT / "Unity/Assets/POBUMO/Editor/IOSAppIconPostprocessor.cs").read_text()
        for guard in ("[PostProcessBuild(999)]", "target != BuildTarget.iOS", "repair_ios_app_icon.py",
                      "UseShellExecute = false", "process.ExitCode != 0", "do not archive"):
            self.assertIn(guard, text)


if __name__ == "__main__":
    unittest.main()

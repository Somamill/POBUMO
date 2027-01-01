"""Source-level checks for the opt-in WidgetKit candidate, not native QA."""
import json
import plistlib
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
WIDGET = ROOT / "widgets/ios"
LOCALES = {"en", "de", "ja", "zh-Hans", "hi", "es", "fr", "ar", "bn", "pt-BR", "ru", "id"}

class Contract(unittest.TestCase):
    def test_static_widget_no_data_or_unverified_routes(self):
        source = (WIDGET / "PobumoPlayWidget.swift").read_text()
        for token in ("import WidgetKit", "@main", "StaticConfiguration", ".systemSmall", "policy: .never", "TimelineEntry", "Open POBUMO", "containerBackground"):
            self.assertIn(token, source)
        for token in (".widgetURL(", "Link(", "AppIntent", "UserDefaults", "FileManager", "URLSession", "UIApplication", "group.", "reloadAllTimelines", "Timer("):
            self.assertNotIn(token, source)
        self.assertNotIn("BuildPlayer", source)

    def test_extension_identity_and_no_entitlements(self):
        info = plistlib.loads((WIDGET / "Info.plist").read_bytes())
        self.assertEqual(info["NSExtension"], {"NSExtensionPointIdentifier": "com.apple.widgetkit-extension"})
        self.assertEqual(info["CFBundlePackageType"], "XPC!")
        self.assertEqual(info["CFBundleIdentifier"], "$(PRODUCT_BUNDLE_IDENTIFIER)")
        self.assertEqual(info["CFBundleShortVersionString"], "$(MARKETING_VERSION)")
        self.assertEqual(info["CFBundleVersion"], "$(CURRENT_PROJECT_VERSION)")
        self.assertFalse(list(WIDGET.glob("*.entitlements")))
        self.assertNotIn("CFBundleURLTypes", info)

    def test_widget_strings(self):
        catalog = json.loads((WIDGET / "Localizable.xcstrings").read_text())
        self.assertEqual(set(catalog["strings"]), {"Open POBUMO", "Open the game."})
        for entry in catalog["strings"].values():
            self.assertEqual(set(entry["localizations"]), LOCALES)
            for lang, loc in entry["localizations"].items():
                self.assertTrue(loc["stringUnit"]["value"].strip())
                self.assertEqual(loc["stringUnit"]["state"], "translated" if lang == "en" else "needs_review")

if __name__ == "__main__":
    unittest.main()

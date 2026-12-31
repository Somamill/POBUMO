"""Check the Android source plug-in's wiring; not a Unity/Gradle build."""
import unittest
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "Unity/Assets/Plugins/Android/PobumoWidget.androidlib"
MAIN = ROOT / "src/main"
A = "{http://schemas.android.com/apk/res/android}"


class Contract(unittest.TestCase):
    def test_receiver_and_provider(self):
        manifest = ET.parse(MAIN / "AndroidManifest.xml").getroot()
        self.assertEqual(manifest.findall("uses-permission"), [])
        receiver = manifest.find("application/receiver")
        self.assertEqual(receiver.get(A + "name"), "com.somamill.pobumo.widget.PlayWidget")
        self.assertEqual(receiver.get(A + "exported"), "false")
        self.assertEqual(receiver.find("intent-filter/action").get(A + "name"),
                         "android.appwidget.action.APPWIDGET_UPDATE")
        self.assertEqual(receiver.find("meta-data").get(A + "resource"),
                         "@xml/pobumo_play_widget")
        provider = ET.parse(MAIN / "res/xml/pobumo_play_widget.xml").getroot()
        self.assertEqual(provider.get(A + "initialLayout"), "@layout/pobumo_play_widget")
        self.assertEqual(provider.get(A + "updatePeriodMillis"), "0")
        self.assertEqual(provider.get(A + "widgetCategory"), "home_screen")

    def test_static_content_and_explicit_tap(self):
        layout = ET.parse(MAIN / "res/layout/pobumo_play_widget.xml").getroot()
        self.assertEqual(layout.get(A + "id"), "@+id/pobumo_play")
        self.assertEqual(layout.get(A + "text"), "@string/pobumo_widget_label")
        for directory in ("values", "values-ja", "values-de"):
            strings = ET.parse(MAIN / "res" / directory / "pobumo_widget.xml").getroot()
            self.assertTrue(strings.find("string[@name='pobumo_widget_label']").text)
        source = (MAIN / "java/com/somamill/pobumo/widget/PlayWidget.java").read_text()
        self.assertIn("getLaunchIntentForPackage(context.getPackageName())", source)
        self.assertIn("PendingIntent.FLAG_IMMUTABLE", source)
        self.assertIn("setOnClickPendingIntent(R.id.pobumo_play, open)", source)
        self.assertNotIn("startActivity(", source)
        self.assertNotIn("putExtra(", source)
        self.assertNotIn("setTextViewText(", source)
        self.assertIn("namespace 'com.somamill.pobumo.widget'", (ROOT / "build.gradle").read_text())


if __name__ == "__main__":
    unittest.main()

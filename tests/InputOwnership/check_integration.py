"""Verify the tested pure helper is wired into the actual Unity input path."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
GAME = ROOT / "Unity/Assets/POBUMO/Runtime/CandyGame.cs"
EDITOR = ROOT / "Unity/Assets/POBUMO/Editor/ProjectTasks.cs"


class Integration(unittest.TestCase):
    def test_lost_owner_skips_mouse_and_new_touch(self):
        source = GAME.read_text()
        update = source[source.index("void Update()"):source.index("void OnApplicationFocus")]
        self.assertLess(update.index("touchOwner.BeginFrame"), update.index("Input.GetMouseButtonDown"))
        self.assertLess(update.index("if (frame == TouchFrame.Cancel)"), update.index("if (frame == TouchFrame.Touch)"))
        self.assertIn("CancelGesture();\n                return;", update)
        self.assertIn("touchOwner.IsContinuation(sample.fingerId, sample.phase == TouchPhase.Began)", update)
        self.assertIn("touchOwner.TryCapture(touch.fingerId)", update)
        self.assertNotIn("activeFinger", source)
        self.assertIn("void CancelGesture()\n        {\n            pressed = -1;\n            touchOwner.Clear();", source)

    def test_editor_invokes_same_pure_checks(self):
        source = EDITOR.read_text()
        self.assertIn("public static void Check()\n        {\n            TouchOwnershipChecks.Run();", source)


if __name__ == "__main__":
    unittest.main()

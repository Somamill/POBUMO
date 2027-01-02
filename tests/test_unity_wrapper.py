"""Run the wrapper against disposable fake editor paths; never launch Unity."""
import os
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "scripts/unity"
PIN = "6000.3.29f1"

class WrapperTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.home = Path(self.tmp.name) / "home with spaces"
        self.home.mkdir()
        self.repo = Path(self.tmp.name) / "repo"
        (self.repo / "scripts").mkdir(parents=True)
        (self.repo / "Unity/ProjectSettings").mkdir(parents=True)
        (self.repo / "Unity/ProjectSettings/ProjectVersion.txt").write_text(f"m_EditorVersion: {PIN}\n")
        self.script = self.repo / "scripts/unity"
        self.script.write_bytes(SCRIPT.read_bytes())
        self.env = os.environ.copy()
        self.env.pop("POBUMO_UNITY_EDITOR", None)
        self.env["HOME"] = str(self.home)
        self.editor = self.home / "Unity/Hub/Editor" / PIN / "Editor/Unity"
        self.marker = self.home / "started"
        self.env["MOCK_MARKER"] = str(self.marker)
        self.mock_bin = Path(self.tmp.name) / "bin"
        self.mock_bin.mkdir()
        self.env["PATH"] = str(self.mock_bin) + os.pathsep + self.env["PATH"]
        fake_uname = self.mock_bin / "uname"
        fake_uname.write_text("#!/bin/sh\nprintf 'Linux\\n'\n")
        fake_uname.chmod(0o755)

    def fake_editor(self, editor):
        editor.parent.mkdir(parents=True, exist_ok=True)
        editor.write_text("""#!/bin/bash
printf '%s\\n' "$@" > "$MOCK_MARKER"
while (($#)); do
 if [[ "$1" == -executeMethod ]]; then method="$2"; shift; fi
 if [[ "$1" == -logFile ]]; then
  case "$method" in
   *.Setup) marker="POBUMO_OK setup: fixture";;
   *.Check) marker="POBUMO_OK check: fixture";;
   *.BuildAndroid) marker="POBUMO_OK build: Android fixture";;
   *.BuildIOS) marker="POBUMO_OK build: iOS fixture";;
  esac
  printf '%s\\n' "${MOCK_SUCCESS_MARKER:-$marker}" > "$2"; break
 fi
 shift
done
""")
        editor.chmod(0o755)

    def run_cmd(self, *args):
        return subprocess.run(["bash", str(self.script), *args], env=self.env, capture_output=True, text=True)

    def test_discover_default_linux_and_module(self):
        self.fake_editor(self.editor)
        playback = self.editor.parent / "Data/PlaybackEngines"
        for component in ["SDK", "NDK", "OpenJDK"]:
            (playback / "AndroidPlayer" / component).mkdir(parents=True)
        result = self.run_cmd("doctor", "android")
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertIn("FOUND AndroidPlayer", result.stdout)
        self.assertIn("FOUND bundled Android NDK", result.stdout)
        self.assertFalse(self.marker.exists())

    def test_missing_editor(self):
        result = self.run_cmd("doctor", "android")
        self.assertEqual(result.returncode, 69)
        self.assertIn(PIN, result.stderr)
        self.assertFalse(self.marker.exists())

    def test_missing_module_blocks_native_action(self):
        self.fake_editor(self.editor)
        result = self.run_cmd("android")
        self.assertEqual(result.returncode, 69)
        self.assertIn("AndroidPlayer", result.stderr)
        self.assertFalse(self.marker.exists())
        self.assertEqual(self.run_cmd("doctor", "android").returncode, 69)
        self.assertEqual(self.run_cmd("doctor").returncode, 0)

    def test_actual_wrapper_arguments(self):
        self.fake_editor(self.editor)
        (self.editor.parent / "Data/PlaybackEngines/AndroidPlayer").mkdir(parents=True)
        result = self.run_cmd("android")
        self.assertEqual(result.returncode, 0, result.stderr)
        args = self.marker.read_text().splitlines()
        self.assertEqual(args[args.index("-buildTarget") + 1], "Android")
        self.assertEqual(args[args.index("-projectPath") + 1], str(self.repo / "Unity"))
        self.assertEqual(args[args.index("-executeMethod") + 1], "Pobumo.Editor.ProjectTasks.BuildAndroid")

    def test_macos_layout_and_override(self):
        editor = self.home / "custom editor/Unity.app/Contents/MacOS/Unity"
        self.fake_editor(editor)
        (editor.parent.parent / "PlaybackEngines/iOSSupport").mkdir(parents=True)
        self.env["POBUMO_UNITY_EDITOR"] = str(editor)
        result = self.run_cmd("doctor", "ios")
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertIn("FOUND iOSSupport", result.stdout)
        self.assertFalse(self.marker.exists())

    def test_usage_errors(self):
        self.assertEqual(self.run_cmd("doctor", "wrong").returncode, 64)
        self.assertEqual(self.run_cmd("android", "extra").returncode, 64)

    def test_wrong_success_marker_does_not_pass_android_build(self):
        self.fake_editor(self.editor)
        (self.editor.parent / "Data/PlaybackEngines/AndroidPlayer").mkdir(parents=True)
        for marker in ["POBUMO_OK setup: fixture", "POBUMO_OK build: iOS fixture", "POBUMO_OK generic fixture"]:
            with self.subTest(marker=marker):
                self.env["MOCK_SUCCESS_MARKER"] = marker
                result = self.run_cmd("android")
                self.assertNotEqual(result.returncode, 0, result.stdout)
                self.assertIn("FAIL android", result.stderr)

    def test_each_action_requires_its_matching_marker(self):
        self.fake_editor(self.editor)
        (self.editor.parent / "Data/PlaybackEngines/iOSSupport").mkdir(parents=True)
        for action in ["setup", "check", "ios"]:
            with self.subTest(action=action):
                result = self.run_cmd(action)
                self.assertEqual(result.returncode, 0, result.stderr)

if __name__ == "__main__":
    unittest.main()

"""Host source contract; Unity executes CheckReleaseIdentity in scripts/unity check."""
from pathlib import Path
import unittest

SOURCE = (Path(__file__).resolve().parents[1] /
          "Unity/Assets/POBUMO/Editor/ProjectTasks.cs").read_text(encoding="utf-8")

def method(begin, end):
    return SOURCE.split(begin, 1)[1].split(end, 1)[0]

class ReleaseIdentityContract(unittest.TestCase):
    def test_setup_does_not_write_release_identity(self):
        setup = method("public static void Setup()", "public static void Check()")
        self.assertNotRegex(setup, r"PlayerSettings\.(?:bundleVersion|iOS\.buildNumber|Android\.bundleVersionCode)\s*=")

    def test_release_is_explicit_and_isolated(self):
        self.assertIn("public static void BuildIOSRelease()", SOURCE)
        self.assertIn("static void ValidateReleaseIdentity", SOURCE)
        release = method("public static void BuildIOSRelease()", "static void ValidateReleaseIdentity")
        self.assertLess(release.index("ValidateReleaseIdentity("), release.index("Build(BuildTarget.iOS"))
        for fragment in ["POBUMO_EXPECTED_VERSION", "POBUMO_EXPECTED_BUILD",
                         "PlayerSettings.bundleVersion", "PlayerSettings.iOS.buildNumber",
                         "PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS)",
                         '"Build/iOSRelease"', "!Directory.Exists(path) && !File.Exists(path)",
                         "Build(BuildTarget.iOS, path, BuildOptions.None)"]:
            self.assertIn(fragment, release)
        guard = method("static void ValidateReleaseIdentity", "static void CheckReleaseIdentity")
        for fragment in ["!string.IsNullOrWhiteSpace(expectedVersion)",
                         "!string.IsNullOrWhiteSpace(expectedBuild)",
                         "actualVersion == expectedVersion && actualBuild == expectedBuild",
                         "actualBundle == BundleId"]:
            self.assertIn(fragment, guard)

    def test_release_installs_the_universal_store_icon(self):
        release = method("public static void BuildIOSRelease()", "static void InstallStoreAppIcon")
        self.assertLess(release.index("Build(BuildTarget.iOS"), release.index("InstallStoreAppIcon(path)"))
        install = method("static void InstallStoreAppIcon", "static void ValidateReleaseIdentity")
        for fragment in ('"Unity-iPhone", "Images.xcassets", "AppIcon.appiconset"',
                         '"Assets/POBUMO/Branding/AppIcon.png"',
                         '""idiom"": ""universal""', '""size"": ""1024x1024""'):
            self.assertIn(fragment, install)

    def test_dev_build_unchanged_and_native_checks_called(self):
        self.assertIn('BuildIOS() => Build(BuildTarget.iOS, "Build/iOS");', SOURCE)
        self.assertIn('BuildAndroid() => Build(BuildTarget.Android, "Build/Android/POBUMO.apk");', SOURCE)
        self.assertIn("BuildOptions options = BuildOptions.Development", SOURCE)
        self.assertIn("options = options", SOURCE)
        self.assertIn("CheckReleaseIdentity();", method("public static void Check()", "public static void BuildAndroid()"))
        self.assertEqual(method("static void CheckReleaseIdentity", "static void Build(").count("\n            Reject("), 5)

if __name__ == "__main__":
    unittest.main()

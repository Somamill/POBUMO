using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Pobumo.Editor
{
    /// <summary>Unity can export only the small iPhone icon renditions. Repair the
    /// generated catalog before Xcode compiles or signs it, including direct
    /// BuildIOSRelease exports and builds started from the Unity GUI.</summary>
    public static class IOSAppIconPostprocessor
    {
        [PostProcessBuild(999)]
        public static void Repair(BuildTarget target, string exportPath)
        {
            if (target != BuildTarget.iOS)
                return;

            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
            string helper = Path.Combine(root, "scripts", "repair_ios_app_icon.py");
            if (!File.Exists(helper))
                throw new InvalidOperationException("POBUMO iOS icon repair helper missing.");

            // No shell: the helper only touches the generated, unsigned asset catalog.
            // Xcode requires the Mac system developer tools (including python3).
            var start = new ProcessStartInfo
            {
                FileName = "/usr/bin/python3",
                Arguments = Quote(helper) + " " + Quote(Path.GetFullPath(exportPath)),
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using (var process = Process.Start(start))
            {
                if (process == null)
                    throw new InvalidOperationException("Could not start POBUMO iOS icon repair.");
                if (!process.WaitForExit(30000))
                {
                    process.Kill();
                    throw new InvalidOperationException("POBUMO iOS icon repair timed out.");
                }
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("POBUMO iOS icon repair failed; do not archive.");
            }
            UnityEngine.Debug.Log("POBUMO_OK iOS AppIcon: 1024x1024 Any Appearance");
        }

        static string Quote(string value)
        {
            // ProcessStartInfo parses quotes, but no shell expansion is involved.
            if (value.IndexOfAny(new[] { '"', '\n', '\r', '\\' }) >= 0)
                throw new InvalidOperationException("Unsupported characters in POBUMO export path.");
            return "\"" + value + "\"";
        }
    }
}

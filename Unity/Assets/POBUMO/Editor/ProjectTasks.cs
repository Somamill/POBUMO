using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Pobumo.Editor
{
    public static class ProjectTasks
    {
        const string ScenePath = "Assets/POBUMO/Scenes/Board.unity";
        const string Settings = "Assets/POBUMO/Settings";
        const string BundleId = "com.somamill.pobumo";

        [MenuItem("POBUMO/Set up mobile project")]
        public static void Setup()
        {
            EnsureFolder("Assets/POBUMO", "Settings");
            EnsureFolder("Assets/POBUMO", "Resources");
            string rendererPath = Settings + "/MobileRenderer.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }

            string pipelinePath = Settings + "/MobileURP.asset";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipeline == null)
            {
                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                var serialized = new SerializedObject(pipeline);
                var rendererList = serialized.FindProperty("m_RendererDataList");
                if (rendererList == null)
                    throw new InvalidOperationException("URP renderer data layout changed. Verify the pinned URP version.");
                rendererList.arraySize = 1;
                rendererList.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                pipeline.msaaSampleCount = 2;
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;

            const string materialPath = "Assets/POBUMO/Resources/CandyBase.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                Require(shader != null, "URP Lit shader was not imported.");
                AssetDatabase.CreateAsset(new Material(shader), materialPath);
            }

            ConfigureAppIcons();
            PlayerSettings.productName = "POBUMO";
            PlayerSettings.companyName = "Somamill";
            // Version and per-platform build numbers belong to the selected release, not setup.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("POBUMO_OK setup: URP, portrait, Android ARM64, iPhone");
        }

        public static void Check()
        {
            TouchOwnershipChecks.Run();
            CheckReleaseIdentity();
            var samples = new int[Board.CellCount];
            for (int seed = 0; seed < 100; seed++)
            {
                var board = new Board(seed);
                var copy = new Board(seed);
                Require(board.HasMove() && board.Matches().Count == 0, $"Invalid opening board at seed {seed}.");
                CheckMatchScan(board);
                for (int i = 0; i < Board.CellCount; i++)
                {
                    samples[i] = board.At(i);
                    Require(samples[i] == copy.At(i), $"Seed {seed} did not reproduce.");
                }

                Require(!board.TrySwap(0, Board.Width - 1, out _), "A non-adjacent swap was accepted.");
                for (int i = 0; i < Board.CellCount; i++)
                    Require(board.At(i) == samples[i], "Invalid swap changed the board.");

                List<int> matched = null;
                for (int i = 0; i < Board.CellCount && matched == null; i++)
                {
                    if (i % Board.Width + 1 < Board.Width)
                        board.TrySwap(i, i + 1, out matched);
                    if (matched == null && i + Board.Width < Board.CellCount)
                        board.TrySwap(i, i + Board.Width, out matched);
                }
                Require(matched != null && matched.Count >= 3, "A board with a legal move could not score.");
                int wave = 0;
                while (matched.Count > 0)
                {
                    Require(++wave <= 100, "Unexpectedly long test cascade.");
                    CheckMatchScan(board);
                    board.ClearAndRefill(matched);
                    for (int i = 0; i < Board.CellCount; i++)
                        Require(board.At(i) >= 0 && board.At(i) < Board.Types, "Gravity left an invalid tile.");
                    matched = board.Matches();
                }
                CheckMatchScan(board);
            }

            var burst = new Board(42);
            Require(burst.Burst(0).Count == 4 && burst.Burst(Board.Index(3, 3)).Count == 9,
                "BOOM area was incorrect.");
            CheckRejectedClear();
            Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null, "Board scene did not import.");
            Debug.Log("POBUMO_OK check: 100 seeded boards, swaps, match scan, cascade, BOOM, rejected clears, scene import");
        }

        // Independent per-cell reference, checking that long runs and crossings are
        // emitted once, in exactly the same order as the original match scan.
        static void CheckMatchScan(Board board)
        {
            var matched = board.Matches();
            int cursor = 0;
            for (int cell = 0; cell < Board.CellCount; cell++)
            {
                int x = cell % Board.Width, y = cell / Board.Width, candy = board.At(cell);
                if (candy == Board.Empty)
                    continue;
                int horizontal = 1, vertical = 1;
                for (int i = x - 1; board.At(i, y) == candy; i--) horizontal++;
                for (int i = x + 1; board.At(i, y) == candy; i++) horizontal++;
                for (int i = y - 1; board.At(x, i) == candy; i--) vertical++;
                for (int i = y + 1; board.At(x, i) == candy; i++) vertical++;
                if (horizontal >= 3 || vertical >= 3)
                {
                    Require(cursor < matched.Count && matched[cursor] == cell, "Match scan omitted, duplicated or reordered a cell.");
                    cursor++;
                }
            }
            Require(cursor == matched.Count, "Match scan produced an unexpected cell.");
        }

        static void CheckRejectedClear()
        {
            var board = new Board(42);
            var copy = new Board(42);
            RequireThrows<ArgumentOutOfRangeException>(() => board.Burst(-1), "Negative BOOM center was accepted.");
            RequireThrows<ArgumentOutOfRangeException>(() => board.Burst(Board.CellCount), "Out-of-range BOOM center was accepted.");
            RequireThrows<ArgumentNullException>(() => board.ClearAndRefill(null), "Null clear was accepted.");
            RequireThrows<ArgumentOutOfRangeException>(() => board.ClearAndRefill(new List<int> { 0, Board.CellCount }),
                "Out-of-range clear index was accepted.");
            RequireThrows<ArgumentOutOfRangeException>(() => board.ClearAndRefill(new List<int> { Board.CellCount - 1, -1 }),
                "Negative clear index was accepted.");
            for (int i = 0; i < Board.CellCount; i++)
                Require(board.At(i) == copy.At(i), "Rejected clear changed a board cell.");

            Require(board.ClearAndRefill(new List<int>()).Count == 0, "Empty clear produced falls.");
            var falls = board.ClearAndRefill(board.Burst(0));
            var expected = copy.ClearAndRefill(copy.Burst(0));
            Require(falls.Count == expected.Count, "Rejected clear changed the next refill.");
            for (int i = 0; i < falls.Count; i++)
                Require(falls[i].Column == expected[i].Column && falls[i].StartRow == expected[i].StartRow &&
                        falls[i].EndRow == expected[i].EndRow && falls[i].Candy == expected[i].Candy,
                    "Rejected clear changed seeded fall metadata.");
            for (int i = 0; i < Board.CellCount; i++)
                Require(board.At(i) == copy.At(i), "Rejected clear advanced the replay state.");
        }

        static void RequireThrows<T>(Action attempt, string message) where T : Exception
        {
            try { attempt(); }
            catch (T) { return; }
            throw new InvalidOperationException(message);
        }

        public static void BuildAndroid() => Build(BuildTarget.Android, "Build/Android/POBUMO.apk");
        public static void BuildIOS() => Build(BuildTarget.iOS, "Build/iOS");

        public static void BuildIOSRelease()
        {
            // These must come from the selected App Store Connect version/build plan.
            ValidateReleaseIdentity(
                Environment.GetEnvironmentVariable("POBUMO_EXPECTED_VERSION"),
                Environment.GetEnvironmentVariable("POBUMO_EXPECTED_BUILD"),
                PlayerSettings.bundleVersion,
                PlayerSettings.iOS.buildNumber,
                PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS));
            const string path = "Build/iOSRelease";
            Require(!Directory.Exists(path) && !File.Exists(path),
                "Use a fresh checkout or move the existing iOSRelease output aside; release exports never overwrite it.");
            Build(BuildTarget.iOS, path, BuildOptions.None);
            InstallStoreAppIcon(path);
        }

        static void InstallStoreAppIcon(string exportPath)
        {
            // Unity's legacy icon slots omit the App Store marketing rendition.
            // Xcode generates the device sizes from this universal, Any Appearance image.
            var iconSet = Path.Combine(exportPath, "Unity-iPhone", "Images.xcassets", "AppIcon.appiconset");
            Require(Directory.Exists(iconSet), "Unity did not export the expected iOS app icon catalog.");
            File.Copy("Assets/POBUMO/Branding/AppIcon.png", Path.Combine(iconSet, "AppIcon.png"), true);
            File.WriteAllText(Path.Combine(iconSet, "Contents.json"), @"{
  ""images"": [
    { ""filename"": ""AppIcon.png"", ""idiom"": ""universal"", ""platform"": ""ios"", ""size"": ""1024x1024"" }
  ],
  ""info"": { ""author"": ""xcode"", ""version"": 1 }
}");
        }

        static void ValidateReleaseIdentity(string expectedVersion, string expectedBuild,
            string actualVersion, string actualBuild, string actualBundle)
        {
            Require(!string.IsNullOrWhiteSpace(expectedVersion) && !string.IsNullOrWhiteSpace(expectedBuild),
                "Set POBUMO_EXPECTED_VERSION and POBUMO_EXPECTED_BUILD from the approved release plan.");
            Require(actualVersion == expectedVersion && actualBuild == expectedBuild,
                "Unity Player Settings version/build do not match the approved release plan. Set them explicitly before export.");
            Require(actualBundle == BundleId, "Unity iOS application identifier does not match POBUMO.");
        }

        static void CheckReleaseIdentity()
        {
            ValidateReleaseIdentity("9.8.7", "42", "9.8.7", "42", BundleId);
            void Reject(string version, string build, string actualVersion, string actualBuild, string bundle)
            {
                bool rejected = false;
                try { ValidateReleaseIdentity(version, build, actualVersion, actualBuild, bundle); }
                catch (InvalidOperationException) { rejected = true; }
                Require(rejected, "Release identity mismatch was accepted.");
            }
            Reject(null, "42", "9.8.7", "42", BundleId);
            Reject("9.8.7", " ", "9.8.7", "42", BundleId);
            Reject("9.8.7", "42", "9.8.6", "42", BundleId);
            Reject("9.8.7", "42", "9.8.7", "41", BundleId);
            Reject("9.8.7", "42", "9.8.7", "42", "example.invalid");
        }

        static void Build(BuildTarget target, string path, BuildOptions options = BuildOptions.Development)
        {
            Require(EditorUserBuildSettings.activeBuildTarget == target,
                $"Start Unity with -buildTarget {target}.");
            Require(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset,
                "Run POBUMO setup before building.");
            ConfigureAppIcons();
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? "Build");
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { ScenePath },
                target = target,
                locationPathName = path,
                options = options
            });
            Require(result.summary.result == BuildResult.Succeeded,
                $"{target} build ended with {result.summary.result} ({result.summary.totalErrors} errors).");
            Debug.Log($"POBUMO_OK build: {target} → {path}");
        }

        static void ConfigureAppIcons()
        {
            const string path = "Assets/POBUMO/Branding/AppIcon.png";
            if (AssetImporter.GetAtPath(path) is TextureImporter importer &&
                importer.textureShape != TextureImporterShape.Texture2D)
            {
                importer.textureShape = TextureImporterShape.Texture2D;
                importer.SaveAndReimport();
            }

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            Require(icon != null, "POBUMO app icon did not import.");

            foreach (var target in new[] { NamedBuildTarget.iOS, NamedBuildTarget.Android })
            {
                var sizes = PlayerSettings.GetIconSizes(target, IconKind.Application);
                if (sizes.Length == 0)
                    continue;

                var icons = new Texture2D[sizes.Length];
                Array.Fill(icons, icon);
                PlayerSettings.SetIcons(target, icons, IconKind.Application);
            }
        }

        static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
                AssetDatabase.CreateFolder(parent, name);
        }

        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}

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
            CheckReleaseIdentity();
            var samples = new int[Board.CellCount];
            for (int seed = 0; seed < 100; seed++)
            {
                var board = new Board(seed);
                var copy = new Board(seed);
                Require(board.HasMove() && board.Matches().Count == 0, $"Invalid opening board at seed {seed}.");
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
                board.ClearAndRefill(matched);
                for (int i = 0; i < Board.CellCount; i++)
                    Require(board.At(i) >= 0 && board.At(i) < Board.Types, "Gravity left an invalid tile.");
            }

            var burst = new Board(42);
            Require(burst.Burst(0).Count == 4 && burst.Burst(Board.Index(3, 3)).Count == 9,
                "BOOM area was incorrect.");
            Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null, "Board scene did not import.");
            Debug.Log("POBUMO_OK check: 100 seeded boards, swaps, matches, gravity, BOOM, scene import");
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

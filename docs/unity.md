# Unity mobile development

The project pins **Unity 6000.3.29f1** (6.3 LTS) and **URP 17.3.0**. On Apple Silicon Macs, use the Apple Silicon editor. Linux x86_64 is an alternative for Android development when the matching licensed editor and modules are installed. Unity Hub provides the editor, mobile modules, and license management.

1. Install [Unity Hub](https://docs.unity.com/en-us/hub/install-hub-win-mac) and sign in with your Unity ID. Activate the appropriate Unity license in Hub before running batch commands.
2. Install [6000.3.29f1](https://unity.com/releases/editor/whats-new/6000.3.29f1) with **iOS Build Support** and **Android Build Support**, including the Android SDK, NDK, and OpenJDK child modules. With the [official Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli) installed and authenticated, use `unity install 6000.3.29f1 -a arm64 -m ios android --cm`.
3. Run `scripts/unity doctor`, `scripts/unity setup`, and `scripts/unity check`. Setup creates the project's URP assets and applies the mobile presets. In the graphical editor it is also available from **POBUMO → Set up mobile project**.
4. Add the `Unity/` directory in Hub and open the **Board** scene. Press Play. Use the Game view's portrait aspect ratio for mouse testing.

## Linux Android build readiness

Use the official [Unity Hub Linux installer](https://docs.unity.com/en-us/hub/install-hub-linux) or [Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli) on an authorized Linux x86_64 runner. Default Hub installation is `~/Unity/Hub/Editor/6000.3.29f1/Editor/Unity`; for a custom location pass the real executable with `POBUMO_UNITY_EDITOR` (not a symlink/wrapper). Activate a valid license and install the matching editor plus Android Build Support with SDK, NDK and OpenJDK child modules. Do not substitute unrelated system SDK/NDK versions or a different Unity release. The wrapper does not install, license or sign anything.

```sh
scripts/unity doctor android
scripts/unity setup
scripts/unity check
scripts/unity android
```

`doctor android` fails early when the exact editor path or AndroidPlayer module is unavailable. The regular `doctor` reports both platform modules, and the Android doctor also lists bundled tool directories. This is a path check, not a license, compiler, device or SDK validation. The development APK is not a publishable AAB or proof of Play Console readiness. Validate installation, portrait touch and save/resume on the target device; leave publishing and release signing to an explicit authorized release workflow.

## Background development

| Command | Result |
|---|---|
| `scripts/unity check` | Imports and compiles the project, then checks 100 seeded boards and scene import. |
| `scripts/unity android` | Builds an ARM64 development APK in `Unity/Build/Android/`. Run setup first. |
| `scripts/unity ios` | Exports a development Xcode project in `Unity/Build/iOS/`. Run setup first. |

The wrapper uses headless batch mode and defaults to quiet output. Give each background job its own Unity checkout when concurrent Unity runs are needed. The Unity import cache remains reusable between runs. Full logs stay in `Unity/Logs/pobumo/`. Set `POBUMO_UNITY_EDITOR` for a nonstandard install or `POBUMO_UNITY_LOG_DIR` to redirect logs. Unity licensing still applies to batch mode.

Xcode handles iPhone signing and installation. Before store release, verify both stores' current SDK and signing requirements, use the final icon, and profile animations and touch behavior on physical phones.

## Cascade and touch checks

During a cascade the board keeps cleared candy objects for reuse by shape and color. In the Unity Profiler, compare the first refill with later refills of the same kinds. Check that reused candies appear at full size above their column, including after BOOM, a reshuffle and Play Again. On a phone, start a swipe, background the app before lifting your finger, then return. The canceled gesture should leave the board alone and the next swipe should work.

The board camera fits the full backing inside the screen safe area between the score and BOOM controls. On a portrait phone or in the Device Simulator, compare full and notched layouts. Verify that the outer cells stay visible, short swipes move one cell, and a resize cancels a held gesture. With BOOM armed, dragging away or releasing on another cell keeps the charge. A tap on the same cell fires it.

## Lost touch ownership regression

The existing input handler cancels a held gesture if its finger disappears from Unity's touch list without Ended/Canceled, or the same finger ID unexpectedly begins a new gesture. Cancellation clears the pressed cell and ignores the entire frame, so an unrelated touch or synthesized mouse release cannot complete an old swipe or BOOM. The next fresh press can be captured; overlapping fingers never inherit the released owner's gesture. No board/scoring/move-limit changes or extra animation/haptics. Focus, pause and resize still call the same cancellation path.

The pure helper and deterministic checks are included in the actual editor `scripts/unity check`. On a non-Unity host, with the official .NET 8 SDK installed, run `dotnet run --project tests/InputOwnership/InputOwnership.csproj -c Release` (no external project dependencies). This executes the exact helper/editor checks including a baseline guard model; it does not emulate Unity's input runtime. Also run `python3 tests/InputOwnership/check_integration.py` for source-level integration checks.

Host verification for this draft: exact C# helper/editor check source compiled with official Microsoft.Net.Compilers.Toolset 4.11.0 Roslyn compiler and Microsoft.NETCore.App 8.0.25 (runtime SHA512 verified from official release metadata: a5de21857fe5169ec78c704c7163a9d6487a755396651c2412d242ffc2614c7571186cac4c3b4e4c99e7bdf716676d28a59d499862c6a6fd7b8180d1e3997383), 1,000 deterministic sequences passed. Unity 6000.3.29f1 unavailable on Linux; actual touch input/animations/device tests not performed.

Native acceptance on the pinned Unity editor/iPhone/Android: swipe and BOOM on edge/corner cells, two overlapping fingers (first owner only), lift/cancel one finger while another remains, background/resume mid-gesture, rotate/resize, touch over HUD, touch then mouse where supported, busy cascade and new valid gesture after every cancellation. Confirm no phantom moves/BOOM, score/charge/move count unchanged for canceled actions, no input lockout, normal touch/mouse controls and animation remain responsive. Do not claim native frame-rate or a shipped build from host tests.
## Local iOS release export (explicit identity)

The public iOS version is 1.0 per the repository's December availability note. This source does not select a new release version or build number. Project setup no longer resets the marketing version to the prototype value `0.1.0`; it also leaves the iOS build number and Android version code untouched. Fresh Unity-generated settings are not evidence of a published build: configure the intended marketing version and build number in **Player Settings** after checking the existing App Store Connect record (including uniqueness), or reuse a verified local release configuration.

Run `scripts/unity setup` and `scripts/unity check` first in a disposable, closed-editor checkout. Confirm the exact approved version/build in Player Settings. The normal `scripts/unity ios` remains a **development** export and must not be submitted. For a separate nondevelopment Xcode project export, provide the two exact expected values yourself (the placeholders are deliberately not valid release choices):

```sh
cd Unity
export POBUMO_EXPECTED_VERSION='<approved-marketing-version>'
export POBUMO_EXPECTED_BUILD='<approved-iOS-build-number>'
editor="${POBUMO_UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity}"
"$editor" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget iOS \
  -executeMethod Pobumo.Editor.ProjectTasks.BuildIOSRelease -logFile "$PWD/Logs/pobumo/ios-release.log"
```

This method checks both explicitly supplied values against Unity's actual settings and the existing bundle identifier before starting a build. It does not set the version/build, query App Store Connect, create signing credentials or upload. It uses `BuildOptions.None` and refuses to overwrite an existing `Build/iOSRelease` output. Check successful process exit and `POBUMO_OK build` in the log; failure or an incomplete output must not be treated as a release.

**Native acceptance gate:** with Unity 6000.3.29f1 + iOS module and licensed editor, capture actual settings, run Setup twice, confirm unchanged version/iOS build/Android code, run Check (includes matching and five mismatching release identities), then test missing and mismatching expected values through the actual release entry point (must reject before output), and one matching export to a fresh directory. Inspect generated Xcode project/build settings and the final signed archive's actual application bundle ID, `CFBundleShortVersionString` and `CFBundleVersion`; confirm Release/nondevelopment behavior, physical iPhone gameplay and approved signing. Do not submit until those match the approved App Store record. There is no native macOS Store build target declared here. Android remains development-only in this wrapper.

Host verification: `python3 tests/check_release_identity.py` (source contracts only). Unity API references: [bundleVersion](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PlayerSettings-bundleVersion.html), [iOS buildNumber](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PlayerSettings.iOS-buildNumber.html), [BuildOptions](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/BuildOptions.html).

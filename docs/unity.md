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

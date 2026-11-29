# Unity mobile development

The project pins **Unity 6000.3.29f1** (6.3 LTS) and **URP 17.3.0**. On this Mac, use the Apple Silicon editor. Unity Hub provides the editor, mobile modules, and license management.

1. Install [Unity Hub](https://docs.unity.com/en-us/hub/install-hub-win-mac) and sign in with your Unity ID. Activate the appropriate Unity license in Hub before running batch commands.
2. Install [6000.3.29f1](https://unity.com/releases/editor/whats-new/6000.3.29f1) with **iOS Build Support** and **Android Build Support**, including the Android SDK, NDK, and OpenJDK child modules. With the [official Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli) installed and authenticated, use `unity install 6000.3.29f1 -a arm64 -m ios android --cm`.
3. Run `scripts/unity doctor`, `scripts/unity setup`, and `scripts/unity check`. Setup creates the project's URP assets and applies the mobile presets. In the graphical editor it is also available from **POBUMO → Set up mobile project**.
4. Add the `Unity/` directory in Hub and open the **Board** scene. Press Play. Use the Game view's portrait aspect ratio for mouse testing.

## Background development

| Command | Result |
|---|---|
| `scripts/unity-rules` | Compiles and tests the board rules with Unity’s bundled C# compiler. It runs without opening the editor or validating a scene. |
| `scripts/unity check` | Imports and compiles the project, then checks 100 seeded boards and scene import. |
| `scripts/unity android` | Builds an ARM64 development APK in `Unity/Build/Android/`. Run setup first. |
| `scripts/unity ios` | Exports a development Xcode project in `Unity/Build/iOS/`. Run setup first. |

The wrapper uses headless batch mode and defaults to quiet output. Give each background job its own Unity checkout when concurrent Unity runs are needed. The Unity import cache remains reusable between runs. Full logs stay in `Unity/Logs/pobumo/`. Set `POBUMO_UNITY_EDITOR` for a nonstandard install or `POBUMO_UNITY_LOG_DIR` to redirect logs. Unity licensing still applies to batch mode.

Xcode handles iPhone signing and installation. Before store release, verify both stores' current SDK and signing requirements, use the final icon, and profile animations and touch behavior on physical phones.

## Reuse an iPhone simulator

Use the iOS Simulator runtime already installed with Xcode.

On Apple Silicon, set the iOS Player settings to **Simulator SDK** and choose **ARM64** for **Simulator Architecture**. You can then switch the SDK back to **Device SDK** for normal development. The simulator export selects Simulator SDK during the build and restores the previous SDK afterward.

```sh
xcrun simctl list devices available
scripts/ios-sim YOUR_EXISTING_IPHONE_UDID
```

The command exports a simulator-specific Xcode project, builds without device signing, and installs and launches on the selected existing simulator. It keeps the device Xcode export separate and does not create or erase simulators. Use `scripts/unity ios-sim` for the export alone. A simulator launch is a smoke check. Touch feel, haptics, and performance still require a physical phone.

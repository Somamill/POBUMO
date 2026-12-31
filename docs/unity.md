# Unity mobile development

The project pins **Unity 6000.3.29f1** (6.3 LTS) and **URP 17.3.0**. On this Mac, use the Apple Silicon editor. Unity Hub provides the editor, mobile modules, and license management.

1. Install [Unity Hub](https://docs.unity.com/en-us/hub/install-hub-win-mac) and sign in with your Unity ID. Activate the appropriate Unity license in Hub before running batch commands.
2. Install [6000.3.29f1](https://unity.com/releases/editor/whats-new/6000.3.29f1) with **iOS Build Support** and **Android Build Support**, including the Android SDK, NDK, and OpenJDK child modules. With the [official Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli) installed and authenticated, use `unity install 6000.3.29f1 -a arm64 -m ios android --cm`.
3. Run `scripts/unity doctor`, `scripts/unity setup`, and `scripts/unity check`. Setup creates the project's URP assets and applies the mobile presets. In the graphical editor it is also available from **POBUMO → Set up mobile project**.
4. Add the `Unity/` directory in Hub and open the **Board** scene. Press Play. Use the Game view's portrait aspect ratio for mouse testing.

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

## Android Home Screen launch widget

The Android development candidate includes a **Play POBUMO** launcher widget through `Assets/Plugins/Android/PobumoWidget.androidlib` (Unity 6.3 Android Library plug-in), with English, German and Japanese widget labels. It resolves the installed package's actual launcher activity. Placing the widget does not load Unity, start a round or schedule periodic work. Tapping it opens the normal app; a cold start follows the existing prototype's ordinary board initialization. The widget shows no score or other player data. It does not promise a saved round or start an extra challenge implementation. Android app and library IDs, app signing and game logic remain separate.

Before distribution, run `python3 scripts/check_widget.py` (source checks), `scripts/unity doctor`, `scripts/unity setup`, `scripts/unity check` and `scripts/unity android`. Inspect APK manifest merge for the receiver/provider and install on a disposable Android device profile. Add the widget in a fresh install: placing or resizing must not launch the game; tap opens the same normal game; background and tap while a board is active must not reset it unnecessarily. Verify remove/re-add, force-stop/reboot, locale fallbacks and launcher accessibility. Native build and device results cannot be inferred from source checks.

The iOS target is an exported Xcode project, not a checked-in WidgetKit host. A real iOS widget needs a reproducible extension target, extension signing/provisioning and native lifecycle tests; no App Group or extension capability was added. No current desktop/web host is claimed. The Android widget is not evidence that any Apple widget was shipped.

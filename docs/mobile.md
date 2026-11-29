# Mobile development

## iOS

1. Install the standard Godot 4.7.2 export templates and select Xcode with `xcode-select`.
2. In **Project → Export → iOS**, enter your Apple Developer Team ID locally. Confirm the draft bundle ID `com.somamill.pobumo` is the one you want to register.
3. Export to an empty `build/ios/` directory. Open the generated Xcode project, select automatic signing, and run it on a physical iPhone.
4. Before TestFlight, verify the app icon, launch behavior, privacy declarations, and signing. Run a Release archive in Xcode.

[Godot iOS export guide](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html)

## Android

1. Install the standard Godot 4.7.2 Android export templates, OpenJDK 17, and the Android SDK packages listed in the Godot export guide. Set the Java and Android SDK paths under **Editor Settings → Export → Android**.
2. Use the **Android** preset to export an ARM64 debug APK. Install it on a physical phone and verify the Mobile renderer and touch behavior.
3. For a Play release, install the Gradle build template and export a signed AAB. Keep the upload key and passwords out of the repository.

[Godot Android export guide](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_android.html)

## First production milestone

- Build a single polished level using original candy meshes, a candy-twister mascot, BOOM particles, sound, and haptics. Keep candy silhouettes distinguishable by shape.
- Add authored objectives and seeded levels, then playtest move budgets and cascade chains. Introduce BOOM in the first level and give players a clear preview of the affected tiles.
- Verify phone safe areas, touch targets, accessibility settings, suspend/resume, and device frame time. Target 60 FPS on a representative iPhone and midrange Android phone.
- Add level progression and local saves after the single-level experience is enjoyable. Prepare a final 1024 px icon, store screenshots, and English and Japanese listing copy.

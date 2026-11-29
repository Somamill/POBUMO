# POBUMO product brief

POBUMO / ポブモ is an original 3D match-three game for iOS and Android. Players should want another level because the board is fun to play, the cascades are satisfying, and a loss is quick to retry. Design for ages 4–99 with simple instructions, readable text, large touch targets, shape cues alongside color, and both swipe and tap controls.

## Core loop

1. Swap adjacent candies and match three. Cascades charge the player-directed BOOM blast.
2. Meet the score target before running out of moves. Retry the same seeded board for free or advance after a clear.
3. Earn 30 coins per clear, a rank every five clears, and a Candy Pass tier every three clears. The free pass awards 80 bonus coins per tier.
4. Keep playing. Levels generate from their number. Difficulty rises gently and then plateaus while new board seeds continue.

## Economy

| Feature | First playable version | Release intent |
| --- | --- | --- |
| Coins | Earned through clears and free pass tiers. Buy the Berry Blue theme for 120 coins. | Earned through play and spent on optional cosmetics. |
| Gems | Editor purchase preview with isolated local progress and test gems. | Fixed-price native store purchases with verified transactions and a recoverable balance. |
| Candy Pass | Permanent free track. The editor preview can unlock the premium track for 100 test gems and earn Jelly Sky at Tier 2. | Free progression for all players. Optional premium cosmetics through the adult purchase flow. |

Core progression stays free. Use clear prices and direct choices. Omit paid power, loot boxes, energy limits, purchase prompts during play, expiring rewards, countdowns, and streak penalties. Before enabling real purchases, configure both stores, test the native purchase lifecycle including interrupted transactions and duplicate delivery, and verify platform requirements for child-directed games. The editor reverse-digit gate is a local preview of the flow.

## Art and controls

Use a blue-and-pink palette with bright candies, glossy 3D materials, readable contrast, and rounded navigation. Preserve portrait safe areas and separate candy shapes enough to identify them without relying on color. Play, Pass, and Shop stay visible. Verify on small and large phones, including touch areas and text sizing.

Use Clash Royale as a visual clarity reference. Aim for bold silhouettes, clear separation between pieces and the board, focused lighting, and effects that leave the next move easy to read. Use original POBUMO candy shapes, characters, interface, and animations. Check the board at actual phone size with young players and older adults.

Use installed Blender in background mode for original animation. Keep the editable Blender scene and source script alongside the associated Unity asset. The first BOOM and victory animation uses 12 pre-rendered frames from [CandyBurst.blend](../art/CandyBurst.blend). The atlas keeps playback inexpensive on phones.

## Beta and release goals

1. **Reliable saves and interchangeable cosmetics.** Store cosmetic ownership separately from the equipped theme. Add a picker so players can switch between all owned themes, including Berry Blue and Jelly Sky. Test save migrations and recovery from corrupt data. Decide and document whether an interrupted level resumes or restarts before the wider beta. Keep real-money balances and entitlements out of `PlayerPrefs`. [Unity PlayerPrefs documentation](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PlayerPrefs.html)
2. **A Candy Pass with visible milestones.** Preview upcoming rewards on the free and optional premium tracks. Add a small set of meaningful cosmetic milestones such as candy skins, trails, and board themes. Keep the pass permanent and every level and retry free.
3. **Audience, privacy, and purchase readiness.** Decide whether to apply for Apple’s Kids Category and declare the intended age groups accurately on Google Play. Run playtests without ads or third-party analytics. Before enabling live Gems purchases, validate the parental flow, pending and cancelled payments, duplicate delivery, and recovery after reinstall. Verify transactions on the backend and credit Gems once per transaction. Review the exported iOS privacy manifest and both stores’ disclosures against the shipped app and SDKs. [Apple App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/) · [Google Play Families Policies](https://support.google.com/googleplay/android-developer/answer/9893335)
4. **English and Japanese localization.** Move player-facing text into string tables before adding screens. Use a font with Japanese glyph coverage and test longer strings and locale-aware number formatting on the smallest supported phone. [Unity Localization documentation](https://docs.unity3d.com/ja/6000.0/Manual/com.unity.localization.html)
5. **Repeatable store builds.** Add documented commands for a signed Android App Bundle and an iOS release archive alongside the development outputs. Validate the actual artifacts against current store SDK requirements, Android 16 KB page-size compatibility, signing, and store upload validation. Use the pinned Unity editor and mobile modules through the dot. workflow and record the toolchain versions used for each release. [Android page-size guidance](https://developer.android.com/guide/practices/page-sizes) · [Apple submission requirements](https://developer.apple.com/app-store/submitting/)

## Development handoff

Use the public [dot. Unity mobile profile](https://github.com/Somamill/dot-agent-toolsuite/blob/main/docs/UNITY_MOBILE.md) and [contributor setup](../CONTRIBUTING.md). Use the pinned Unity 6.3 LTS editor and URP, the Unity CLI, and the Mac's existing simulators. Run the rules check before editor checks and reuse a single heavy background job at a time. Confirm any user-facing visuals or interaction claims in an actual game view.

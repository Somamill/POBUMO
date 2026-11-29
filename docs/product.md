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

Use installed Blender in background mode for original animation. Keep the editable Blender scene and source script alongside the associated Unity asset. The first BOOM and victory animation uses 12 pre-rendered frames from [CandyBurst.blend](../art/CandyBurst.blend). The atlas keeps playback inexpensive on phones.

## Development handoff

Use the public [dot. Unity mobile profile](https://github.com/Somamill/dot-agent-toolsuite/blob/main/docs/UNITY_MOBILE.md) and [contributor setup](../CONTRIBUTING.md). Use the pinned Unity 6.3 LTS editor and URP, the Unity CLI, and the Mac's existing simulators. Run the rules check before editor checks and reuse a single heavy background job at a time. Confirm any user-facing visuals or interaction claims in an actual game view.

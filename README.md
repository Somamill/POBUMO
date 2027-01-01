# POBUMO · ポブモ

[![Docs: Unity](https://img.shields.io/badge/Docs-Unity-26374D?style=flat&logo=github&logoColor=white)](docs/unity.md) [![Support: Privacy](https://img.shields.io/badge/Support-Privacy-26374D?style=flat&logo=github&logoColor=white)](docs/support-and-privacy.md) [![Reddit: Max on dot.](https://img.shields.io/badge/Reddit-Max%20on%20dot.-AD3000?style=flat&logo=reddit&logoColor=white)](https://www.reddit.com/user/dot-app/)

[App Store](https://apps.apple.com/jp/app/pobumo/id6841948756) | [Play the source prototype](#play-the-prototype) | [Unity build guide](docs/unity.md) | [Support and privacy](docs/support-and-privacy.md) | [Max's dot. profile](https://www.reddit.com/user/dot-app/) | [Support Max on Ko-fi](https://ko-fi.com/somamill)

<img src="Unity/Assets/POBUMO/Branding/AppIcon.png" width="96" alt="POBUMO's smiling candy twister surrounded by glossy gummies">

**Pop. Match. Boom.** An original 3D candy match-three game by Max Miller and Bill Hua.

**Published:** The [iPhone App Store listing](https://apps.apple.com/jp/app/pobumo/id6841948756) describes campaign and Infinite play. The default source branch is a single-level Unity prototype with iOS export and Android development build support. This is not an Android Store release or proof of the source commit used for the published build.

**Documentation:** English · [日本語](OVERVIEW.ja.md) · [Deutsch](OVERVIEW.de.md)

[Mac toolchain](https://github.com/Somamill/dot-agent-toolsuite/blob/main/docs/UNITY_MOBILE.md)

In the source prototype, swipe to swap candies. Match three to start a cascade and charge **BOOM**, a blast that clears any 3 × 3 area you choose. The prototype level gives you **24 moves** to reach **2,100 points**.

## Play the prototype

Install Unity **6000.3.29f1** with iOS and Android build support. Open `Unity/` in Unity Hub, choose **POBUMO → Set up mobile project**, then open the **Board** scene and press Play.

For a background setup, run these commands from the repository root with the graphical editor closed:

```sh
scripts/unity doctor
scripts/unity setup
scripts/unity check
```

| Platform | Development output |
| --- | --- |
| Android | `scripts/unity android` builds an ARM64 APK. |
| iOS | `scripts/unity ios` exports an Xcode project. |

## Development roadmap

The default branch contains a single-level prototype. A run gives the player 24 moves to reach 2,100 points and matching charges the 3 × 3 BOOM. The [endless prototype](https://github.com/Somamill/POBUMO/pull/2) and [design and gameplay roadmap](https://github.com/Somamill/POBUMO/pull/3) are candidates for the next iteration.

- **First round.** Watch a new player make a legal swap, recognize a cascade and aim BOOM without coaching. Record where input or feedback is unclear on a small iPhone and an Android phone. Use this result to choose the next tutorial change.
- **Reliable boards.** Cover rejected swaps, edge and corner blasts, cascade scoring and the last move with repeatable boards. For the seeded candidate, replay the same seed and moves and compare the final score and board. [Board logic](Unity/Assets/POBUMO/Runtime/Board.cs)
- **Smooth cascades.** Profile frame time and allocations across the same long cascade on both phones. Check touch responsiveness after pause and resume. Gate progression additions on an understandable first round and repeatable results.

## Developers

**Max Miller** and **[Bill Hua](https://github.com/billhua1999)**.

[Support Max on Ko-fi](https://ko-fi.com/somamill)

# POBUMO

POBUMO / ポブモ is an original 3D match-three puzzle game prototype for iOS and Android built with Unity.

[Prototype and mobile build instructions](README.md)

**Documentation:** English · [日本語](OVERVIEW.ja.md) · [Deutsch](OVERVIEW.de.md)

<p align="center">
  <img src="Unity/Assets/POBUMO/Branding/AppIcon.png" width="224" alt="POBUMO's smiling candy twister surrounded by glossy gummies">
</p>

<h1 align="center">POBUMO · ポブモ</h1>
<p align="center"><strong>Pop. Match. Boom.</strong></p>
<p align="center">A 3D match-three game for iPhone and Android</p>
<p align="center"><a href="https://apps.apple.com/us/app/pobumo/id6841948756">App Store</a> · <a href="#play-the-prototype">Play the prototype</a> · <a href="docs/unity.md">Mobile build guide</a> · <a href="https://github.com/Somamill/dot-agent-toolsuite/blob/main/docs/UNITY_MOBILE.md">Mac toolchain</a></p>

Swipe to swap candies. Match three to start a cascade and charge **BOOM**, a blast that clears any 3 × 3 area you choose. The prototype level gives you **24 moves** to reach **2,100 points**.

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

## Developers

**Max Miller** and **[Bill Hua](https://github.com/billhua1999)**.

[Support Max on Ko-fi](https://ko-fi.com/somamill)

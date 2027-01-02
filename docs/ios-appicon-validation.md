# POBUMO iOS AppIcon export gate

Apple flagged 1.0.1 build 4 on 3 January 2027 JST with ITMS-91111. Inspection of the actual generated export showed only the 60pt @2x/@3x phone slots; the original tracked PNG is opaque 1024×1024 RGB. The new iOS-only Unity postprocessor invokes a standard-library Python helper after export, before Xcode archive/signing, preserving existing non-Any-Appearance icon entries and unrelated catalog metadata. It fails closed on invalid source or repair failure. Apple documents the single-size 1024px Any Appearance asset: https://developer.apple.com/documentation/xcode/configuring-your-app-icon.

For an already generated **unsigned** Xcode export, from repository root:

```sh
python3 scripts/repair_ios_app_icon.py Unity/Build/iOSRelease
python3 scripts/repair_ios_app_icon.py Unity/Build/iOSRelease --check
python3 tests/check_ios_app_icon.py
```

Use the same original icon, not a resized small rendition. A local Mac Xcode asset-compiler check on a disposable copy of the rejected generated catalog failed before repair (missing slot); after repair, four host tests passed and `xcrun actool` successfully compiled the catalog; `assetutil --info` confirmed opaque 1024×1024 Icon Image named AppIcon, rendition POBUMO-1024.png. No native Unity regeneration, app archive, signing, upload or App Store acceptance observed in this candidate; verify actual postprocessor execution on a fresh export, compile the exact catalog, then inspect the archive before any separately authorized delivery. Do not edit an already signed IPA. Existing version/build and release-mode requirements remain independent (#16).

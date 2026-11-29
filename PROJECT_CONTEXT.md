# POBUMO project context

POBUMO is a portrait 3D match-three game for iOS and Android. The game owns its original visuals, levels, and sound. The dot. kit governs the shared development workflow. The app icon is in `Unity/Assets/POBUMO/Branding/`.

See [the product brief](docs/product.md) for endless progression, the two currencies, Candy Pass, age accessibility, and art direction.

## Sources and checks

| Area | Source | Check |
| --- | --- | --- |
| Board rules | `Unity/Assets/POBUMO/Runtime/Board.cs` | `scripts/unity-rules` |
| Progression, coins and Candy Pass | `Unity/Assets/POBUMO/Runtime/PlayerProgress.cs` | `scripts/unity-rules` |
| Blender celebration | `art/CandyBurst.blend` and `art/candy_burst.py` | Render atlas and trigger BOOM or a level clear |
| Presentation and touch input | `Unity/Assets/POBUMO/Runtime/CandyGame.cs` and the Board scene | Simulator or physical-phone play and capture |
| URP and platform builds | `Unity/Assets/POBUMO/Editor/ProjectTasks.cs` | `scripts/unity setup`, then the platform build |
| Existing iOS simulators | `scripts/ios-sim` | Select one available simulator by ID and run a launch smoke check |

Unity is pinned in `Unity/ProjectSettings/ProjectVersion.txt`. The only release targets are iOS and Android. The prototype UI is English and Japanese brand copy is documented. Localization, final art, physical-device performance evidence and production signing are pending.

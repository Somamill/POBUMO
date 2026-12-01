# POBUMO project context

POBUMO is a portrait 3D match-three game for iOS and Android. The game owns its original visuals, levels, and sound. The dot. kit governs the shared development workflow. The app icon is in `Unity/Assets/POBUMO/Branding/`.

## Sources and checks

| Area | Source | Check |
| --- | --- | --- |
| Board rules | `Unity/Assets/POBUMO/Runtime/Board.cs` | `scripts/unity-rules` |
| Presentation and touch input | `Unity/Assets/POBUMO/Runtime/CandyGame.cs` and the Board scene | Simulator or physical-phone play and capture |
| URP and platform builds | `Unity/Assets/POBUMO/Editor/ProjectTasks.cs` | `scripts/unity setup`, then the platform build |
| Existing iOS simulators | `scripts/ios-sim` | Select one available simulator by ID and run a launch smoke check |

Unity is pinned in `Unity/ProjectSettings/ProjectVersion.txt`. The only release targets are iOS and Android. The prototype UI is English and Japanese brand copy is documented. Localization, final art, physical-device performance evidence and production signing are pending.

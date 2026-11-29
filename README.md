# POBUMO · ポブモ

**Pop. Match. Boom.** Pronounced **po-BOO-mo**.

An original portrait-first 3D match-three game for iOS and Android. Swipe neighboring candies to match three. Cascades multiply the score and charge **BOOM**, which clears a 3 × 3 area chosen by the player. The first playable board has a 2,100-point target and 24 moves.

## Run locally

Open `project.godot` in [Godot 4.7.2 Standard](https://godotengine.org/download/archive/4.7.2-stable/) and press **F6** with the board scene open or **F5** from any scene. The editor preview also accepts mouse drags or two adjacent clicks. The project uses GDScript and the Mobile renderer.

```sh
godot --headless --editor --import --quit
godot --headless --script res://tools/check.gd
```

- `game/board_model.gd` handles seeded boards, matching, gravity, and refills.
- `game/board_view.gd` handles 3D candy meshes, the touch interface, animations, and scoring.
- `assets/brand/` holds the prototype app icon.
- [Mobile build and production plan](docs/mobile.md) covers export and the path to a device-tested vertical slice.

Store working title **Pobumo — Candy Match**. App Store name acceptance and trademark clearance are pending.

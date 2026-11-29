# POBUMO

The Unity 6.3 LTS project uses URP and lives in `Unity/`.

- Read the relevant files under `Unity/Assets/POBUMO/`. Use `rg` and target exact paths. Avoid recursively scanning `Unity/Library`, `Unity/Logs`, or builds.
- Run `scripts/unity doctor` to locate the editor and `scripts/unity-rules` for a fast gameplay-rules check. Run `scripts/unity check` to verify editor import and compilation. Use `scripts/unity setup` once per checkout. Close that checkout in the graphical editor before running batch commands.
- For background work use Unity batch mode through `scripts/unity`. Keep full logs local. Read compiler diagnostics or the bounded failure excerpt before opening more of a log. Use `ios` or `android` only when device output or a platform check is needed.
- Preserve mobile portrait controls, the `com.somamill.pobumo` draft ID, and deterministic board rules. Keep signing material, logs, builds, and project-local caches out of Git. Commit Unity asset `.meta` files with their assets.
- POBUMO is an original game. Use original art, sounds and levels. Keep `main` buildable and report checks that could not run.

## Product direction

Read [the product brief](docs/product.md) before changing gameplay, presentation, or monetization. Build an original portrait 3D match-three game for ages 4–99 with endless seeded levels, satisfying cascades, visible rank progression, and free retries. Keep the blue-and-pink look, large readable controls, swipe and tap input, and distinct candy shapes. Use original animation sources from [the Blender art folder](art/).

Keep Coins earned by playing and Gems reserved for native purchases. The permanent Candy Pass advances by playing, with a free track and an optional cosmetic premium track. Production purchases require an adult flow and verified native transactions. Keep the editor economy separate from production. Never tie core moves, difficulty, or retries to payment.

Use the [beta and release goals](docs/product.md#beta-and-release-goals) when planning work on saves, cosmetics, Candy Pass, audience and privacy, localization, or store builds.

Use Clash Royale as a reference for readability at phone size. Prioritize clear silhouettes, large controls, and restrained effects while using original POBUMO art and layout.

## Contributor setup

Follow [CONTRIBUTING.md](CONTRIBUTING.md) and keep [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md) current. Use the dot. toolkit's public Unity mobile profile for host parity. Verify before making visual or device claims. During routine development run one heavy job at a time. Reuse an existing suitable simulator and select it explicitly. GitHub Actions and store publication require separate owner authorization.

In Codex, use Unity's official Codex plugin and the relevant Unity guidance alongside the pinned CLI and project wrappers.

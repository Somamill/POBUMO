# POBUMO

The Unity 6.3 LTS project uses URP and lives in `Unity/`.

- Read the relevant files under `Unity/Assets/POBUMO/`. Use `rg` and target exact paths. Avoid recursively scanning `Unity/Library`, `Unity/Logs`, or builds.
- Run `scripts/unity doctor` to locate the editor, then `scripts/unity check` for gameplay changes. Use `scripts/unity setup` once per checkout. Close that checkout in the graphical editor before running batch commands.
- For background work use Unity batch mode through `scripts/unity`. Keep full logs local. Read compiler diagnostics or the bounded failure excerpt before opening more of a log. Use `ios` or `android` only when device output or a platform check is needed.
- Preserve mobile portrait controls, the `com.somamill.pobumo` draft ID, and deterministic board rules. Keep signing material, logs, builds, and project-local caches out of Git. Commit Unity asset `.meta` files with their assets.
- POBUMO is an original game. Use original art, sounds and levels. Keep `main` buildable and report checks that could not run.

## Game design

Read the [design bible](docs/design-bible.md) and [gameplay roadmap](docs/roadmap.md) before changing gameplay, presentation, progression, or monetization.

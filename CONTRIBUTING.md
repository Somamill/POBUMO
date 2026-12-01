# Contributing to POBUMO

Open the [dot. Mac tooling profile](https://github.com/Somamill/dot-agent-toolsuite/blob/main/docs/UNITY_MOBILE.md), then read this repository's [agent instructions](AGENTS.md) and [project context](PROJECT_CONTEXT.md). A contributor can start their agent with the prompt below.

> Read the dot. Unity Mobile tooling profile, then POBUMO's AGENTS.md and PROJECT_CONTEXT.md. Compare the profile and repo pins with this Mac. Install the missing required tools from their official sources. Run doctor, setup and check in the background. Reuse an available iPhone simulator when testing iOS. Report exact checks and anything blocked by licensing, signing, hardware, or permissions.

Use one Unity job per checkout. Keep logs local and report the exit code plus relevant failure lines. Run `scripts/unity-rules` for fast feedback on game rules, then `scripts/unity check` before opening a pull request. For visible changes, capture the relevant native flow and state which device or simulator produced it. Keep tokens, signing files, user data, and build caches local.

## Versioning and releases

- Use short-lived branches and a pull request into `main`. Include a summary, exact commands and results, and any device evidence.
- Record user-visible changes under **Unreleased** in [CHANGELOG.md](CHANGELOG.md).
- When cutting a verified release, use a SemVer tag such as `v0.1.0`. Keep Unity's display version consistent with the tag and use monotonically increasing Android and iOS build numbers.
- Keep store submissions manual. Record the tag, source SHA, platform build numbers, artifact checksums, and device evidence before submitting. Keep signing material local.

[Semantic Versioning](https://semver.org/)

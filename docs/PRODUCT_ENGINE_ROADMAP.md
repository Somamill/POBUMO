# Product and engine roadmap — POBUMO

Proposal 2027-01-02. Default main `d08f9e6ce78c60d126e0e5aa45dfbada77dd8ca2`: Unity 6000.3.29f1 / URP 17.3.0, portrait 7×8 six-color board with legal swaps, cascades, 24 moves / 2,100 points and chargeable 3×3 BOOM. See [README](../README.md), [Unity build](unity.md), [AGENTS](../AGENTS.md). iOS1.0 was documented as published; Android development output is not proof of shipping. #2 endless prototype and #3 design bible are candidates, not integrated gameplay. We want an original satisfying, accessible puzzle game, not monetization-driven compulsion.

## P0 — Deterministic board and input engine

- Reconcile existing PRs #8/#10 (pooling, safe area, bounded match scan/invalid clear), #14/#17 (lost touch ownership, held gesture and HUD changes), #15 (Linux preflight), #16 (preserve release version and explicit iOS export). Verify ancestry and dependencies against latest main. Do not blindly combine older patches already landed or duplicate feature sources.
- Keep `Board.cs` pure rules: seed, swap/rollback, match set, clear/refill, reshuffle and BOOM. UI `CandyGame.cs` owns one explicit input gesture identity and immutable accepted action until resolved. Guard invalid or repeated callbacks; focus loss, pause, pointer reuse, resize and reset cancel intent. Don't consume charge or moves on failed gesture. Keep deterministic cell order/cascade wave scoring. Replay action sequence reproduces board, score and charge.
- Render state is separate from authoritative board. Pool by candy kind; reset position/scale/visual timeline when reused. Serialize only logical board state, not animation transforms. Stable safe-area layout and touch targets; no piece clips. Measure actual frame timing/allocations on old iPhone and midrange Android before claiming performance.

**Gate:** 100+ seeded boards from existing checker plus targeted tests for no moves, invalid clear, cross/overlap match uniqueness, corner/edge BOOM, last-move win/fail, held first finger + second HUD tap, lost touch, reused ID, pause/resume/orientation, deterministic replay. Pair native real two-finger checks with host rule tests; no stale visual action or inconsistent score. Frame trace p95 and memory across long cascades on same physical devices.

## P1 — Progression and level engine

- Reconcile #2 endless and #3 design bible only after P0. Make a small versioned level schema (dimensions/rules, move budget, goals, obstacles, board seed, reward) with a deterministic objective dependency graph and validation against impossible or dead starts. Start with 10–20 genuinely distinct original levels, including score, target collection, limited-moves and an original obstacle (e.g. break a fragile sugar envelope with adjacent match). Add objective counters independent of score, define interaction ordering for BOOM / cascade / overlapping matches / last move. No paid extra moves required to finish; no manipulative lives timer or purchase pressure. Use authored tutorial boards and progressive teaching.
- Add local versioned progression/save and resume: atomically persist accepted board state, seed/RNG replay position, objective/moves/charge, level unlocks/settings and best completion. A corrupt old save cannot wipe unrelated progress. Resume from stable board boundary, offer restart/replay. Validate migration and rollback; don't assume cloud unless later opted in.
- Improve first-session and feedback engine: short tactile/visual combos, understandable charge and aiming, accessible icon+shape palette (not color-only), reduced motion, independently controlled haptics and sound/music toggles. No long tutorials or blocking popups. New players must perform a swap, recognize cascade and fire BOOM without coaching; measure outcome, not time trapped in app.
- Optional daily puzzle as a replayable deterministic challenge from date + rules version + seed. Display historical puzzles (no missed-day penalties, guilt messaging, energy gates, pay-to-win or mandatory network). Avoid fake online leaderboards and state claims. Add practice/hint mode with no cliff in ordinary progress.

**Gate:** solve or demonstrate attainable goal for each authored level via deterministic test/playthrough; verify same seed and move sequence across native platforms; interruption mid-animation does not consume action twice; reboot and corrupted save migration preserve validated progress; color-deficiency/VoiceOver and small/safe-area screen checks. Record human first-session playtest and original asset provenance.

## P2 — Distribution and polish

Review #11 Android launcher and #13 iOS launch-only widget drafts. Test both on real launcher/device; default activation only until a documented route exists; no private state or fake daily challenge link. Native EN/DE/JA first then shared locale list verified with no unclipped strings. Keep original 3D assets and Unity metas; test audio/sfx mute, haptic and reduced-motion behavior in actual runtime. Opt-in monetization only where eligible; no manipulative rewards or accidental charges; explicit price and restore using platform SDK only when actual approved products exist. Preserve `com.somamill.pobumo` and current real release version; #16 must prevent version resets. Do not release solely on headless evidence.

## Competitor patterns (independently implemented)

- [Royal Match](https://www.dreamgames.com/games/royal-match): variety, original themed progression and understandable special-combo decisions.
- [Candy Crush](https://play.google.com/store/apps/details?id=com.king.candycrushsaga): clear goals and varied blockers/offline play (do not copy its purchase pressure).
- [Homescapes level guide](https://playrix.helpshift.com/hc/en/14-homescapes/faq/1087-how-do-i-play-match-3-levels/) and [elements catalogue](https://playrix.helpshift.com/hc/en/14-homescapes/section/151-match-3-elements/): model independent objective and blocker semantics.
- [Grindstone](https://apps.apple.com/us/app/grindstone/id1357426636) and [daily puzzle discovery](https://apps.apple.com/us/ipad/room/6786840984): fresh optional offline challenge, no streak trap.
- [Township match-3 guide](https://playrix.helpshift.com/hc/en/3-township/faq/16465-match-3/) and [Apple games design guidance](https://developer.apple.com/design/human-interface-guidelines/designing-for-games): distinct objectives and platform-oriented onboarding, feedback and accessibility.
- [Apple puzzle accessibility examples](https://www.apple.com/newsroom/2026/08/apple-arcade-levels-up-with-block-blast-plus-and-art-of-fauna-cozy-puzzles-plus/): welcoming calm play and accessible challenge. References are genre patterns, not permission to reuse visuals, music, characters or levels.

## Competitor walkthrough and community evidence

See [competitor field notes](COMPETITOR_FIELD_NOTES.md) for documented workflows, video evidence limits, community anecdotes and original acceptance tests.

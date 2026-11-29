# POBUMO gameplay roadmap

Read the [design bible](design-bible.md) before changing the board, presentation, progression, or economy. Mark milestones complete when their acceptance checks pass.

| Priority | Work | Acceptance check |
| --- | --- | --- |
| 1. First ten levels | Teach tap and swipe, goals, cascades, and BOOM through short seeded levels. Introduce BOOM on a board where its effect is easy to see. | Players across the intended age range can make a move, explain the goal, and use BOOM with little help. The same seed and move sequence produce the same result. |
| 2. Match and cascade feedback | Tune the candy pop, sparkles, refill bounce, and rising chimes. Preserve the saved sound toggle. Add reduced motion for strong effects and consider an original voice cue once the basics pass. | Players can follow a chain and locate the next move on small and large phones. The score, moves, charge, and results remain clear with audio off and reduced motion enabled. |
| 3. Fair difficulty and free retry | Playtest the first ten levels and sample later seeds. Review dead boards and repeated one-move losses. Keep results honest and retry immediate. | The loss screen shows the actual goal, score, and moves. A retry restores the same starting board. Purchases, loss history, and session length have no effect on board odds, move budgets, or retry access. |
| 4. Permanent progression and stopping points | Make rank and Candy Pass milestones visible. Store cosmetic ownership separately from the selected theme. Resume the last settled checkpoint and explain the behavior in-game. | Players can leave and return to their board, rank, and cosmetics. Migration and corrupt-save recovery pass. Milestones remain available on the permanent track. |
| 5. Optional social experiments | Start with a personal best or voluntary sharing. Record the audience, privacy, and moderation decisions before implementing any comparison with other players. | Sharing starts with a deliberate player action. The core game remains fully playable without an account, expiry, or competition. |

Record first-move comprehension, goal recognition, clears, reasons for retrying or stopping, and board readability during cascades. Use consented, age-appropriate playtests, with adult involvement for children. Run the project’s gameplay and editor checks. For visual changes, also record the phone or portrait simulator used and the outcome.

## Follow-up from the wired iPhone playtest

The [Candy Crush Saga playtest](playtests/candy-crush-ios.md) records the opening levels, screen flow, feedback, and interruption checks. These follow-up items apply to POBUMO’s own mechanics and artwork.

| Priority | Work | Acceptance check |
| --- | --- | --- |
| P0 | Verify interruption recovery on a physical iPhone and Android handset. Exercise Home and app switching, screen lock, an interrupted gesture, an in-progress cascade, a settled checkpoint, and a win or loss screen. | Warm return preserves the board and settled counters. A held gesture cannot spend a move on return. If the process is terminated mid-cascade, the last settled board restores consistently. Return after a win cannot duplicate Coins or Pass credit. |
| P0 | Verify how music and effects handle interruptions before changing the audio system. | Music and effects remain silent while backgrounded, resume once when appropriate, respect mute and system audio interruptions, and never replay an old match on return. |
| P1 | Prototype an objective HUD and authored starter levels with one collection goal and one blocker-clearing goal alongside score levels. | Players can name the objective without prompting. The HUD shows what is left separately from remaining moves. Every target decrement corresponds to a visible clear, and the same seed and moves reproduce goal progress and refills. |
| P1 | Prototype one visually distinct special piece and an optional, delayed hint that clears as soon as play resumes. | A short lesson lets a new player predict the special’s effect. A valid hinted move can be found with shape cues and without sound. Idle hints are quiet, never overlap a guided lesson, and can be disabled. Tap and swipe spend the same number of moves for identical actions. |
| P1 | Improve feedback pacing for ordinary matches, multi-wave cascades, BOOM, and victory. Add a skippable victory sequence if testing shows it helps. | Keep the goal HUD readable. Reduced Motion preserves the same state and result. Skipping and waiting both award identical progression exactly once and return control promptly. |
| P2 | Test separately saved music and effects controls, and prototype a compact chapter view if progress is hard to locate. | Players can quiet music while keeping move feedback. A chapter view, if pursued, lets players reach their current level in one action and makes the next permanent milestone easy to find. |

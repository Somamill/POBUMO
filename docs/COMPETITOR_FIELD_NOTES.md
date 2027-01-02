# Competitor field notes — POBUMO

Research date 2027-01-02. Companion to [roadmap](PRODUCT_ENGINE_ROADMAP.md) and [agent handoff](LLM_PRODUCT_HANDOFF.md). Public developer gameplay guides, official store gallery and YouTube walkthrough descriptions reviewed; YouTube frames/full transcripts and native device interaction unavailable. Not an independent playthrough or algorithm audit. User posts/reviews are anecdotes; no claim competitors manipulate odds based on spending.

## Verified objective and control workflow

**Royal Match** — [official level guide](https://dreamgames.helpshift.com/hc/en/3-royal-match/faq/4-how-can-i-play-the-levels/?f=creating-and-using-the-power-ups&l=en&s=gameplay-guide), [power-up rules](https://dreamgames.helpshift.com/hc/en/3-royal-match/faq/6-creating-and-using-the-power-ups/), [developer product page](https://www.dreamgames.com/games/royal-match), [App Store listing/gallery](https://apps.apple.com/us/app/royal-match/id1482155847).

Documented objectives at top left and remaining moves top right communicate success independent of score. Matching creates special items activated by touch and combined. Completed goals unlock areas; failure follows exhausted moves. Future authorized walkthrough leads: [independent iOS/Android levels 1–15](https://www.youtube.com/watch?v=N48L1HiaIGc), [2026 new-account levels 1–50](https://www.youtube.com/watch?v=ZRkyBxLXCY4); descriptions establish scope but do not prove exact early-game frames.

POBUMO already has swap rules, score/moves, cascade and charged BOOM. Keep distinctive 7×8 board and original game; do not duplicate competitor candy icons, levels, special-piece visuals, sounds/music, characters or full combos. Gap: learnable transparent path from beginner puzzle to harder original levels, not merely endless score counter.

## Player friction (not verified algorithms)

- [January 2027 discussion](https://www.reddit.com/r/RoyalMatch/comments/1yyz8ck/i_give_up_on_this_game/) describes frustration with low allotted moves and perception of purchase pressure.
- [Repeated hard levels discussion](https://www.reddit.com/r/RoyalMatch/comments/1xk4tg6/giving_up_too_many_hard_levels_in_a_row/) includes player struggling through retries and finding starting booster placements unhelpful.
- [Difficulty disagreement](https://www.reddit.com/r/RoyalMatch/comments/1k3bq7b) includes view that strategy and level variance matter; not all find progression too hard.
- [iPad store reviews](https://apps.apple.com/us/app/royal-match/id1482155847?platform=ipad) include praise of ad-free play and complaints about reduced moves and purchase pressure. No inference about prevalence, intent or manipulation.

## Original workflow and new acceptance gates

1. **Transparent goal HUD and fair replay.** One always-visible objective card shows target progress, remaining legal moves and optional score, exact end-state reason. Show BOOM target area while aiming; cancel with no cost. Optional one-tap valid-move hint, never perform move. Test no legal move, partial goal completion, last move triggering multiple goals, tap vs swipe, hint unavailable state. Charge/moves consumed only for accepted actions.
2. **Difficulty evidence before release.** Store versioned authored level schema and fixed seed/rules version. Add bounded solution/reachability harness and verified witness traces where practical; distinguish demonstrated solvability from search timeout. Blind novice/experienced testers on same build, first try, retry counts, misunderstood rules and optional hint. Calibrate from evidence, not purchase state. Regression: same seed and actions produce identical results regardless of account, purchase, retry count and platform; no manipulative economy, timed lives or paid-only solvability.
3. **Honest marketing and fast recovery.** Actual board/BOOM in captures, not invented side games. Free immediate retry, practice, optional historical daily puzzles; no missed-day penalties. Force background/restart at stable-save boundary, assert no repeated reward/move loss. Small-screen goal count, shape+color accessibility and independent sound/haptic settings.

Runtime/native/Store gates from roadmap apply. No paid product, account, analytics, publication or external music/assets in this research update.

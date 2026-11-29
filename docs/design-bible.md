# POBUMO design bible

POBUMO is an original portrait 3D match-three game for ages 4–99. A good session can be one puzzle or several. Players should understand their options, see how their moves paid off, and be able to stop or retry whenever they choose. See the [gameplay roadmap](roadmap.md) for milestones and acceptance checks.

## Gameplay and progression

- Use a deterministic seed per level. Keep retries reproducible. Let cascades emerge from the player's move, gravity, and the seeded refill. Award known points and progression for visible actions. Charge BOOM through play and let the player choose where it lands.
- Teach the first moves with reproducible positions. Give early levels generous move budgets, clear goals, and opportunities to learn cascades and BOOM. Increase difficulty gently after players learn those mechanics.
- Show the score goal, remaining moves, and result. When a player falls short, report the actual score and offer an immediate free retry. Use playtests to catch unfair levels and frequent one-move losses.
- Give players clear stopping points. Keep ranks, milestones, and the Candy Pass permanent. Coins come from play. Gems are reserved for verified native purchases through an adult flow, with optional cosmetics as the benefit. Every core move, level, and retry is free.
- Keep portrait one-handed play, tap and swipe controls, large hit targets, and distinct candy silhouettes. Make the board understandable with sound muted or colors hard to distinguish.
- Keep lives, refill timers, paid continues, loot boxes, expiring rewards, loss-based offers, and streak penalties out of the game. Review audience, privacy, and moderation before adding social comparison. Begin with private milestones or voluntary sharing, with no time-limited rank pressure.

## Art and sound

- Build on original Blender candy shapes, a glossy blue-and-pink palette, and clear separation between candy and tray. Use familiar candy textures and a warm tone. Give Play, Pass, and Shop recognizable icons and generous touch areas.
- Give each match a brief squash and pop, small sparkles centered on the cleared candies, and a short chime. Show the chain count and raise the pitch as cascades build. Reserve the biggest bursts for BOOM and level clears. Let effects settle before the next decision.
- Preserve the original “Sugar Rush” music and the saved sound toggle. An original spoken celebration is an optional experiment for larger moments. Use original wording and a distinct voice, keep cues brief, and check whether they stay pleasant over a session.
- Check contrast and shape recognition at phone size. Provide visual equivalents for sound cues and a lower-motion option for stronger effects.

## Research notes

| Reference pattern | POBUMO design decision |
| --- | --- |
| Variable rewards and unpredictable cascades | Keep cascades varied and reproducible. Use fixed reward rules players can see. |
| Near misses | Show honest progress after a loss and offer a free retry. Keep boards independent of failure history, spending, and session length. |
| Beginner’s luck | Teach through authored positions and forgiving move budgets, with predictable rules from the first level. |
| Scarce lives and forced interruptions | Use short levels, natural stopping points, and reliable progress recovery. |
| Unfinished-task tension | Make the next goal and last saved milestone easy to find when a player chooses to return. |
| Animated praise, chimes, and candy nostalgia | Use original candy art and proportionate feedback. Test whether the presentation feels welcoming and remains readable. |
| Frictionless play and endless levels | Maintain a short learning curve, one-handed play, and a long sequence of seeded puzzles with visible rank and pass milestones. |
| Social comparison, timed races, and FOMO | Start with optional sharing or personal milestone history. Review future social ideas for audience, privacy, and moderation. |

Reward-prediction-error research describes the difference between expected and observed rewards. In a simulated slot-machine study, near misses increased desire to continue under some conditions and were rated less pleasant than full misses. A 2025 meta-analysis found a general tendency to resume interrupted tasks and no overall recall advantage. These are research findings from other settings. POBUMO playtests should measure comprehension, enjoyment, and fairness directly. [Reward prediction error review](https://pubmed.ncbi.nlm.nih.gov/27069377/) · [Gambling near-miss study](https://pubmed.ncbi.nlm.nih.gov/19217383/) · [Interruption and resumption meta-analysis](https://doi.org/10.1057/s41599-025-05000-w)

The Candy Crush write-ups are design references for the above patterns. Treat proposed links between candy aesthetics, praise, and comfort as hypotheses. [The Guardian](https://www.theguardian.com/science/blog/2014/apr/01/candy-crush-saga-app-brain) · [TIME](https://time.com/archive/7066052/candy-crush-saga-the-science-behind-our-addiction/) · [Yu-kai Chou](https://yukaichou.com/gamification-study/game-mechanics-research-candy-crush-addicting/)

using System;
using System.Collections.Generic;

namespace Pobumo.Editor
{
    internal static class BoardChecks
    {
        internal static void Run()
        {
            var samples = new int[Board.CellCount];
            for (int seed = 0; seed < 100; seed++)
            {
                var board = new Board(seed);
                var copy = new Board(seed);
                Require(board.HasMove() && board.Matches().Count == 0, $"Invalid opening board at seed {seed}.");
                for (int i = 0; i < Board.CellCount; i++)
                {
                    samples[i] = board.At(i);
                    Require(samples[i] == copy.At(i), $"Seed {seed} did not reproduce.");
                }

                Require(!board.TrySwap(0, Board.Width - 1, out _), "A non-adjacent swap was accepted.");
                for (int i = 0; i < Board.CellCount; i++)
                    Require(board.At(i) == samples[i], "Invalid swap changed the board.");

                List<int> matched = null;
                for (int i = 0; i < Board.CellCount && matched == null; i++)
                {
                    if (i % Board.Width + 1 < Board.Width)
                        board.TrySwap(i, i + 1, out matched);
                    if (matched == null && i + Board.Width < Board.CellCount)
                        board.TrySwap(i, i + Board.Width, out matched);
                }
                Require(matched != null && matched.Count >= 3, "A board with a legal move could not score.");
                board.ClearAndRefill(matched);
                for (int i = 0; i < Board.CellCount; i++)
                    Require(board.At(i) >= 0 && board.At(i) < Board.Types, "Gravity left an invalid tile.");
            }

            var burst = new Board(42);
            Require(burst.Burst(0).Count == 4 && burst.Burst(Board.Index(3, 3)).Count == 9,
                "BOOM area was incorrect.");
        }

        internal static void RunProgression()
        {
            var player = new PlayerProgress();
            Require(player.level == 1 && player.Rank == 1 && player.Tier == 0, "New player starts on level one.");
            int firstSeed = player.Seed;
            Require(player.Complete(1) == 30 && player.coins == 30, "A clear grants coins.");
            Require(player.Complete(1) == 0 && player.coins == 30, "An old clear cannot grant rewards twice.");
            Require(player.Seed != firstSeed && player.Seed == new PlayerProgress { level = 2 }.Seed,
                "The next level has its own repeatable seed.");
            Require(!player.UnlockPremium(), "Premium cannot be purchased without gems.");
            player.gems = 100;
            Require(player.UnlockPremium() && player.gems == 0 && !player.PremiumTheme && !player.UnlockPremium(),
                "Unlocking premium spends gems once and respects the tier gate.");
            Require(player.Complete(2) == 30 && player.Complete(3) == 110 && player.Tier == 1 &&
                player.PassSteps == 0 && player.coins == 170, "Every third win grants the free tier reward once.");
            Require(player.UnlockBerryTheme() && player.coins == 50 && !player.UnlockBerryTheme(),
                "The earned theme spends only coins.");
            player.Complete(4);
            player.Complete(5);
            Require(player.Rank == 2, "Every fifth win increases rank.");
            player.Complete(6);
            Require(player.PremiumTheme, "The theme unlocks at Tier 2.");

            for (long level = 7; level <= 10006; level++)
            {
                if (level % 101 == 0)
                {
                    var board = new Board(player.Seed);
                    Require(board.HasMove() && board.Matches().Count == 0, $"Invalid board for Level {level}.");
                }
                Require(player.Complete(level) > 0, $"Missing progression at Level {level}.");
            }
            Require(player.level == 10007 && player.ScoreGoal == 2100 && player.MoveLimit == 22,
                "Level progression continues beyond the difficulty cap.");
        }

        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}

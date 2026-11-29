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

        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}

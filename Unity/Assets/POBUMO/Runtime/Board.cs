using System;
using System.Collections.Generic;

namespace Pobumo
{
    public sealed class Board
    {
        public const int Width = 7;
        public const int Height = 8;
        public const int Types = 6;
        public const int Empty = -1;
        public const int CellCount = Width * Height;

        public readonly struct Fall
        {
            public readonly int Column, StartRow, EndRow, Candy;

            public Fall(int column, int startRow, int endRow, int candy)
            {
                Column = column;
                StartRow = startRow;
                EndRow = endRow;
                Candy = candy;
            }
        }

        readonly Random random;
        readonly int[] cells = new int[CellCount];

        public Board(int seed)
        {
            random = new Random(seed);
            Reshuffle();
        }

        public static bool Contains(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
        public static int Index(int x, int y) => y * Width + x;
        public int At(int x, int y) => Contains(x, y) ? cells[Index(x, y)] : Empty;
        public int At(int index) => cells[index];

        public void Reshuffle()
        {
            do
            {
                Array.Fill(cells, Empty);
                for (int y = 0; y < Height; ++y)
                for (int x = 0; x < Width; ++x)
                {
                    int candy;
                    do
                    {
                        candy = random.Next(Types);
                    }
                    while ((At(x - 1, y) == candy && At(x - 2, y) == candy) ||
                           (At(x, y - 1) == candy && At(x, y - 2) == candy));

                    cells[Index(x, y)] = candy;
                }
            }
            while (!HasMove());
        }

        public bool TrySwap(int first, int second, out List<int> cleared)
        {
            cleared = null;
            if (first < 0 || first >= CellCount || second < 0 || second >= CellCount ||
                Math.Abs(first % Width - second % Width) + Math.Abs(first / Width - second / Width) != 1 ||
                cells[first] == cells[second] || cells[first] == Empty || cells[second] == Empty)
                return false;

            Swap(first, second);
            if (InLine(first) || InLine(second))
            {
                cleared = Matches();
                return true;
            }

            Swap(first, second);
            return false;
        }

        public List<int> Matches()
        {
            // Every run of three or more contains at least one consecutive triple.
            // Mark horizontal and vertical triples, then emit each matching cell only
            // once, in the original row-major order. The scratch space is stack-only.
            Span<bool> matched = stackalloc bool[CellCount];
            matched.Clear();
            for (int y = 0; y < Height; y++)
            for (int x = 2; x < Width; x++)
            {
                int cell = Index(x, y), candy = cells[cell];
                if (candy != Empty && cells[cell - 1] == candy && cells[cell - 2] == candy)
                    matched[cell] = matched[cell - 1] = matched[cell - 2] = true;
            }

            for (int y = 2; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                int cell = Index(x, y), candy = cells[cell];
                if (candy != Empty && cells[cell - Width] == candy && cells[cell - 2 * Width] == candy)
                    matched[cell] = matched[cell - Width] = matched[cell - 2 * Width] = true;
            }

            var result = new List<int>();
            for (int cell = 0; cell < CellCount; cell++)
                if (matched[cell])
                    result.Add(cell);
            return result;
        }

        public bool HasMove()
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                int cell = Index(x, y);
                if ((x + 1 < Width && MakesLine(cell, cell + 1)) ||
                    (y + 1 < Height && MakesLine(cell, cell + Width)))
                    return true;
            }
            return false;
        }

        public List<int> Burst(int center)
        {
            if (center < 0 || center >= CellCount)
                throw new ArgumentOutOfRangeException(nameof(center));

            int x = center % Width, y = center / Width;
            var result = new List<int>(9);
            for (int row = Math.Max(0, y - 1); row <= Math.Min(Height - 1, y + 1); row++)
            for (int col = Math.Max(0, x - 1); col <= Math.Min(Width - 1, x + 1); col++)
                result.Add(Index(col, row));
            return result;
        }

        public List<Fall> ClearAndRefill(List<int> cleared)
        {
            if (cleared == null)
                throw new ArgumentNullException(nameof(cleared));

            // Validate the entire batch before touching the board. Even when an invalid
            // index follows valid ones, a rejected clear must leave the replay state intact.
            foreach (int cell in cleared)
                if (cell < 0 || cell >= CellCount)
                    throw new ArgumentOutOfRangeException(nameof(cleared), cell, "Clear index is outside the board.");

            foreach (int cell in cleared)
                cells[cell] = Empty;

            var falls = new List<Fall>();
            for (int x = 0; x < Width; x++)
            {
                int target = Height - 1;
                for (int y = Height - 1; y >= 0; y--)
                {
                    int candy = At(x, y);
                    if (candy == Empty)
                        continue;
                    if (y != target)
                    {
                        cells[Index(x, target)] = candy;
                        cells[Index(x, y)] = Empty;
                        falls.Add(new Fall(x, y, target, candy));
                    }
                    target--;
                }

                for (int y = target; y >= 0; y--)
                {
                    int candy = random.Next(Types);
                    cells[Index(x, y)] = candy;
                    falls.Add(new Fall(x, y - target - 1, y, candy));
                }
            }
            return falls;
        }

        bool MakesLine(int first, int second)
        {
            if (cells[first] == cells[second])
                return false;
            Swap(first, second);
            bool valid = InLine(first) || InLine(second);
            Swap(first, second);
            return valid;
        }

        void Swap(int first, int second) =>
            (cells[first], cells[second]) = (cells[second], cells[first]);

        bool InLine(int index)
        {
            int x = index % Width, y = index / Width, candy = cells[index];
            return candy != Empty && (AxisMatches(x, y, 1, 0, candy) || AxisMatches(x, y, 0, 1, candy));
        }

        bool AxisMatches(int x, int y, int dx, int dy, int candy)
        {
            bool before = At(x - dx, y - dy) == candy;
            bool after = At(x + dx, y + dy) == candy;
            return (before && (after || At(x - dx * 2, y - dy * 2) == candy)) ||
                   (after && At(x + dx * 2, y + dy * 2) == candy);
        }
    }
}

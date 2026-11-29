using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Assembly-CSharp-Editor")]


namespace Pobumo
{
    [Serializable]
    internal sealed class PlayerProgress
    {
        internal const int CoinsPerWin = 30;
        internal const int CoinsPerTier = 80;
        internal const int WinsPerTier = 3;
        internal const int PremiumPrice = 100;
        internal const int ThemePrice = 120;

        public long level = 1;
        public long coins;
        public int gems;
        public bool premiumPass;
        public bool berryTheme;

        internal long Wins => level - 1;
        internal long Rank => 1 + Wins / 5;
        internal long Tier => Wins / WinsPerTier;
        internal long PassSteps => Wins % WinsPerTier;
        internal bool PremiumTheme => premiumPass && Tier >= 2;
        internal int ScoreGoal => 1050 + (int)Math.Min(Wins, 35) * 30;
        internal int MoveLimit => 27 - (int)Math.Min(Wins / 5, 5);
        internal int Seed => unchecked((int)(level * 2654435761L) ^ (int)(level >> 32));

        internal int Complete(long playedLevel)
        {
            if (playedLevel != level || level == long.MaxValue)
                return 0;

            long previousTier = Tier;
            level++;
            int reward = CoinsPerWin + (Tier > previousTier ? CoinsPerTier : 0);
            coins = Math.Min(coins, long.MaxValue - reward) + reward;
            return reward;
        }

        internal bool UnlockPremium()
        {
            if (premiumPass || gems < PremiumPrice)
                return false;
            gems -= PremiumPrice;
            premiumPass = true;
            return true;
        }

        internal bool UnlockBerryTheme()
        {
            if (berryTheme || coins < ThemePrice)
                return false;
            coins -= ThemePrice;
            berryTheme = true;
            return true;
        }
    }
}

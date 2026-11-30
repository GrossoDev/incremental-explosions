using System;

namespace Shared.Model
{
    public class LuckStat : Stat
    {
        private Random random = new Random();

        public override string SaveKey => "luckStatLevel";

        public LuckStat(int level = 1) : base(level) { }

        public float RollCrit()
        {
            double randomNumber = random.NextDouble();
            double threshold = GetCritChance();

            if (randomNumber <= threshold)
                return 2f;
            else
                return 1f;
        }

        public float RollCoinMultiply()
        {
            double randomNumber = random.NextDouble();
            double threshold = GetCoinMultiplyChance();

            if (randomNumber <= threshold)
                return GetCoinDropMultiplier();
            else
                return 1f;
        }

        public float GetCritChance()
        {
            return Math.Min(0.50f, 0.05f + 0.45f * (1f - (float)Math.Exp(-0.08 * (level - 1))));
        }

        public float GetCoinMultiplyChance()
        {
            return Math.Min(0.50f, 0.05f + 0.45f * (1f - (float)Math.Exp(-0.08 * (level - 1))));
        }

        public float GetCoinDropMultiplier()
        {
            return Math.Min(3.50f, 1.0f + (level - 1) * 0.15f);
        }

        public override int GetUpgradeCost()
        {
            return CalculateExponentialCost(150, 1.50);
        }

        public override string ToString()
        {
            decimal coinDropMultiplier = decimal.Round((decimal)GetCoinDropMultiplier(), 2);
            int critChance = (int)(GetCritChance() * 100);

            return $"Luck = coin drop mult: {coinDropMultiplier}, crit chance: {critChance}% at level {GetLevel()} (costs ${GetUpgradeCost()} to upgrade)";
        }
    }
}

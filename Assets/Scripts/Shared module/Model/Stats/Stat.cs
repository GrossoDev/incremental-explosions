using System;

namespace Shared.Model
{
    public abstract class Stat
    {
        protected int level = 1;

        public abstract string SaveKey { get; }
        public virtual int MinLevel => 1;
        public virtual int DefaultSavedLevel => 1;
        public virtual bool IsRequiredInSave => true;

        public Stat(int level = 1)
        {
            this.level = level;
        }

        public void Upgrade()
        {
            level++;
        }

        public void Downgrade()
        {
            level = Math.Max(0, level - 1);
        }

        public int GetLevel()
        {
            return level;
        }

        public void SetLevel(int newLevel)
        {
            level = Math.Max(MinLevel, newLevel);
        }

        public void Reset()
        {
            level = DefaultSavedLevel;
        }

        public abstract int GetUpgradeCost();

        public virtual bool IsMaxLevel() => false;

        protected int CalculateExponentialCost(int baseCost, double growthRate)
        {
            double rawCost = baseCost * Math.Pow(growthRate, Math.Max(0, level - 1));
            return Math.Max(5, (int)(Math.Round(rawCost / 5.0) * 5));
        }
    }
}
namespace Shared.Model
{
    public class MagnetStat : Stat
    {
        private const int MaxLevel = 1;
        private const int UpgradeCost = 5000;

        public MagnetStat(int level = 0) : base(level) { }

        public int GetCollectionRadius()
        {
            return level >= MaxLevel ? 1 : 0;
        }

        public override int GetUpgradeCost()
        {
            return UpgradeCost;
        }

        public override bool IsMaxLevel()
        {
            return level >= MaxLevel;
        }

        public override string ToString()
        {
            return $"Magnet = {GetCollectionRadius()} at level {GetLevel()} (costs ${GetUpgradeCost()} to upgrade)";
        }
    }
}

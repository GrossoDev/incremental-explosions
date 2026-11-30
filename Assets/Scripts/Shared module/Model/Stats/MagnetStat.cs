namespace Shared.Model
{
    public class MagnetStat : Stat
    {
        private const int MaxLevel = 1;
        private const int UpgradeCost = 3000;

        public override string SaveKey => "magnetStatLevel";
        public override int MinLevel => 0;
        public override int DefaultSavedLevel => 0;
        public override bool IsRequiredInSave => false;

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

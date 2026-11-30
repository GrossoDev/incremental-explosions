using System.Collections.Generic;

namespace Shared.Model
{
    public class Game
    {
        private const int DefaultInitialTax = 150;

        private int currentLevel;
        private int battleCoins;
        private int totalCoins;
        private int nextTax = DefaultInitialTax;
        private bool isVictory;
        private List<Stat> stats = new List<Stat>();
        private readonly GameSerializer serializer = new GameSerializer();
        public static Game Instance { get; private set; } = new Game();

        private Game() { }

        public IReadOnlyList<Stat> GetStats()
        {
            return stats;
        }

        public StatType GetStat<StatType>() where StatType : Stat
        {
            Stat stat = stats.Find(stat => stat is StatType);
            
            return stat as StatType;
        }

        public int GetBattleCoins()
        {
            return battleCoins;
        }

        public void SetBattleCoins(int amount)
        {
            battleCoins = amount;
        }

        public int GetTotalCoins()
        {
            return totalCoins;
        }

        public void SetTotalCoins(int amount)
        {
            totalCoins = amount;
        }

        public int GetCurrentLevel()
        {
            return currentLevel;
        }

        public void SetCurrentLevel(int level)
        {
            currentLevel = level;
        }

        public int GetNextTax()
        {
            return nextTax;
        }

        public void SetNextTax(int amount)
        {
            nextTax = amount;
        }

        public bool IsVictory()
        {
            return isVictory;
        }

        public void SetVictory(bool victory)
        {
            isVictory = victory;
        }

        public void NewGame()
        {
            totalCoins = 0;
            battleCoins = 0;
            currentLevel = 1;
            nextTax = DefaultInitialTax;
            isVictory = false;
            stats = new List<Stat>()
            {
                new TimeStat(),
                new SpeedStat(),
                new RadiusStat(),
                new LuckStat(),
                new DamageStat(),
                new TorchStat(),
                new MagnetStat(),
            };
        }

        public string Serialize()
        {
            return serializer.Serialize(this);
        }

        public void Deserialize(string serialized)
        {
            serializer.Deserialize(this, serialized);
        }
    }
}
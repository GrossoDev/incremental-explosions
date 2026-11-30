using System;
using System.Collections.Generic;

namespace Battle.Model
{
    public class BattleSetup
    {
        public int Width { get; set; } = 40;
        public int Height { get; set; } = 40;
        public bool IsBossLevel { get; set; }
        public List<EnemySpawnRule> EnemiesToSpawn { get; set; } = new List<EnemySpawnRule>();
    }

    public class EnemySpawnRule
    {
        public Type EnemyType { get; set; }
        public int MinimumAmount { get; set; }
        public int MaximumAmount { get; set; }
    }
}

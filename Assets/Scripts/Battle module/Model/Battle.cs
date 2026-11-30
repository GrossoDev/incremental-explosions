using System;
using Shared.Model;

namespace Battle.Model
{
    public class Battle
    {
        private readonly Game game;
        private int width = 40;
        private int height = 40;
        private int roundTime = 15;
        private int remainingTime = 15;
        private Arena arena;
        private Player player;
        private BattleSetup battleSetup;
        private bool isBossBattle;

        public event Action<Arena> ArenaCreated;

        public Battle(Game game = null)
        {
            this.game = game ?? Game.Instance;
        }

        public void Initialize(BattleSetup battleSetup)
        {
            this.battleSetup = battleSetup ?? throw new ArgumentNullException(nameof(battleSetup));
            game.SetBattleCoins(0);

            this.width = battleSetup.Width;
            this.height = battleSetup.Height;

            var timeStat = game.GetStat<TimeStat>();
            roundTime = timeStat.GetRoundTime();
            remainingTime = roundTime;

            CreateArena();
            CreatePlayer();
            SpawnEnemies();
            isBossBattle = battleSetup.IsBossLevel || arena.HasBoss();
        }

        public void SecondElapsed()
        {
            remainingTime = Math.Max(remainingTime - 1, 0);

            if (isBossBattle && IsBossDefeated())
                return;

            bool allEnemiesKilled = !arena.AreThereAnyEntitiesOfType<Enemy>();

            if (allEnemiesKilled)
                SpawnEnemies();
        }

        public Arena GetArena()
        {
            return arena;
        }

        public Player GetPlayer()
        {
            return player;
        }

        public bool IsBossBattle()
        {
            return isBossBattle;
        }

        public bool IsRoundOver()
        {
            if (isBossBattle && IsBossDefeated())
                return true;

            return remainingTime <= 0;
        }

        public bool IsBossDefeated()
        {
            return isBossBattle && !arena.HasBoss();
        }

        public int GetRoundTime()
        {
            return roundTime;
        }

        public int GetRemainingTime()
        {
            return remainingTime;
        }

        private void CreatePlayer()
        {
            Cell playerCell = arena.GetRandomFreeCell();
            player = new Player(playerCell, GridDirection.Up, game);
        }

        private void CreateArena()
        {
            arena = new Arena();
            arena.Initialize(width, height);
            ArenaCreated?.Invoke(arena);
        }

        public void SpawnEnemies()
        {
            foreach (var spawnRule in battleSetup.EnemiesToSpawn)
            {
                int amount = RandomUtils.GetRandomInt(spawnRule.MinimumAmount, spawnRule.MaximumAmount);

                SpawnEntities(spawnRule.EnemyType, amount);
            }
        }

        public void SpawnEntities(Type entityType, int amount)
        {
            if (!entityType.IsSubclassOf(typeof(Entity)))
                throw new ArgumentException($"Tried to spawn {entityType.Name}, which is not an entity.");

            for (int i = 0; i < amount; i++)
            {
                Cell cell = arena.GetRandomFreeCell();

                Activator.CreateInstance(entityType, cell, GridDirection.Down);
            }
        }
    }
}
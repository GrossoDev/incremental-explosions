using System;
using Shared.Model;
using Battle.Model;
using Battle.View;
using System.Collections.Generic;
using System.Linq;

namespace Battle.Presentation
{
    public class BattlePresenter
    {
        private readonly Game game;
        private readonly Model.Battle model;
        private readonly BattleView view;
        private readonly EntityPresenterFactory entityPresenterFactory;
        private ArenaPresenter arenaPresenter;
        private List<BattleConfig> battleProgression;

        public BattlePresenter(BattleView battleView, Game game = null)
        {
            this.view = battleView ?? throw new ArgumentNullException(nameof(battleView));
            this.game = game ?? Game.Instance;
            this.model = new Model.Battle(this.game);
            this.entityPresenterFactory = new EntityPresenterFactory();
            this.model.ArenaCreated += OnArenaCreated;
        }

        public void SecondElapsed()
        {
            model.SecondElapsed();

            if (model.IsRoundOver())
            {
                EndBattle();
            }
        }

        public void EndBattle()
        {
            if (model.IsBossBattle())
            {
                game.SetVictory(model.IsBossDefeated());
                view.NavigateToGameOver();
                return;
            }

            view.NavigateToNextScene();
        }

        public bool IsBossBattle()
        {
            return model.IsBossBattle();
        }

        public bool IsFinalLevel()
        {
            return model.IsBossBattle();
        }

        public int GetCollectedCoins()
        {
            return game.GetBattleCoins();
        }

        public int GetRoundTime()
        {
            return model.GetRoundTime();
        }

        public int GetRemainingTime()
        {
            return model.GetRemainingTime();
        }

        public bool IsRoundOver()
        {
           return model.IsRoundOver();
        }

        public void SetBattleProgression(List<BattleConfig> battleConfigurations)
        {
            this.battleProgression = battleConfigurations;
        }

        public BattleConfig GetBattleConfigForLevel(int level)
        {
            foreach (var battleConfig in battleProgression.Reverse<BattleConfig>())
            {
                if (level >= battleConfig.startingLevel)
                {
                    return battleConfig;
                }
            }

            return battleProgression.First();
        }

        public int GetCurrentLevel()
        {
            return game.GetCurrentLevel();
        }

        public void CreateBattle()
        {
            int currentLevel = GetCurrentLevel();
            BattleConfig battleConfig = GetBattleConfigForLevel(currentLevel);
            BattleSetup setup = BuildSetup(battleConfig);

            model.Initialize(setup);
        }

        private BattleSetup BuildSetup(BattleConfig battleConfig)
        {
            var setup = new BattleSetup
            {
                Width = battleConfig.width,
                Height = battleConfig.height
            };

            foreach (var spawnConfig in battleConfig.enemiesToSpawn)
            {
                setup.EnemiesToSpawn.Add(new EnemySpawnRule
                {
                    EnemyType = spawnConfig.enemyType.GetSerializedType(),
                    MinimumAmount = spawnConfig.minimumAmount,
                    MaximumAmount = spawnConfig.maximumAmount
                });
            }

            return setup;
        }

        private void OnArenaCreated(Arena arena)
        {
            ArenaView arenaView = view.CreateArenaView();
            arenaPresenter = new ArenaPresenter(arena, arenaView);
            arenaPresenter.Initialize();

            arena.EntitySpawned += OnEntitySpawned;
        }

        private void OnEntitySpawned(Entity entity)
        {
            EntityView entityView = view.CreateEntityView(entity.GetType().Name);
            entityPresenterFactory.Create(entity, entityView);
        }
    }
}
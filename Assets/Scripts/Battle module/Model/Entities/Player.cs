using System;
using System.Collections.Generic;
using Shared.Model;
using Battle.Presentation;

namespace Battle.Model
{
    public class Player : Entity
    {
        private const int SlowMoveCooldownTicks = 12;

        private int ticksSinceLastAttack = 1;
        private SpeedStat speedStat;
        private DamageStat damageStat;
        private RadiusStat radiusStat;
        private TorchStat torchStat;
        private LuckStat luckStat;
        private Game game;
        private long slowUntilTick;
        private long nextAllowedMoveTick;
        private long invertedControlsUntilTick;
        private long torchExtinguishedUntilTick;

        public Player(Cell cell, GridDirection direction) : base(cell, direction, new PlayerCollisionHandler())
        {
            this.game = Game.Instance;
            this.speedStat  = game.GetStat<SpeedStat>();
            this.damageStat = game.GetStat<DamageStat>();
            this.radiusStat = game.GetStat<RadiusStat>();
            this.torchStat  = game.GetStat<TorchStat>();
            this.luckStat   = game.GetStat<LuckStat>();
        }

        public float GetTorchRange()
        {
            if (ticksElapsedSinceSpawn < torchExtinguishedUntilTick)
                return 0.1f;

            return torchStat.GetLightRange();
        }

        public float GetTorchIntensity()
        {
            if (ticksElapsedSinceSpawn < torchExtinguishedUntilTick)
                return 0f;

            return torchStat.GetLightIntensity();
        }

        public void ApplySlow(int durationInTicks)
        {
            slowUntilTick = Math.Max(slowUntilTick, ticksElapsedSinceSpawn + durationInTicks);
        }

        public void InvertControls(int durationInTicks)
        {
            invertedControlsUntilTick = Math.Max(invertedControlsUntilTick, ticksElapsedSinceSpawn + durationInTicks);
        }

        public void ExtinguishTorch(int durationInTicks)
        {
            torchExtinguishedUntilTick = Math.Max(torchExtinguishedUntilTick, ticksElapsedSinceSpawn + durationInTicks);
        }

        public void LoseCoins(int amount)
        {
            int currentCoins = game.GetBattleCoins();
            game.SetBattleCoins(Math.Max(0, currentCoins - amount));
        }

        public void TeleportRandomly(int distance)
        {
            Arena arena = GetArena();
            GridPosition currentPosition = GetPosition();
            var candidatePositions = new List<GridPosition>();
            GridDirection[] directions =
            {
                GridDirection.Up,
                GridDirection.Down,
                GridDirection.Left,
                GridDirection.Right
            };

            foreach (GridDirection dir in directions)
            {
                GridPosition farthestValid = currentPosition;
                for (int step = 1; step <= distance; step++)
                {
                    GridPosition next = currentPosition.Add(dir.DeltaX * step, dir.DeltaY * step);
                    if (!arena.IsInsideArena(next))
                        break;

                    farthestValid = next;
                }

                if (!farthestValid.Equals(currentPosition))
                    candidatePositions.Add(farthestValid);
            }

            if (candidatePositions.Count == 0)
                return;

            GridPosition targetPosition = RandomUtils.GetRandomItem(candidatePositions);
            MoveToCell(arena.GetCellAt(targetPosition));
        }

        public override void Tick()
        {
            base.Tick();
            AttackTick();
        }

        public void CollectedCoin(int value)
        {
            int currentCollectedCoins = game.GetBattleCoins();
            game.SetBattleCoins(currentCollectedCoins + value);
        }

        private void AttackTick()
        {
            int ticksBetweenAttacks = speedStat.GetTicksBetweenAttacks();

            if (ticksSinceLastAttack >= ticksBetweenAttacks)
            {
                CreateFireInCell();
                ticksSinceLastAttack = 0;
            }
            else
            {
                ticksSinceLastAttack++;
            }
        }

        private void CreateFireInCell()
        {
            Cell cell = GetCell();

            int fireDamage = (int)(damageStat.GetDamage() * luckStat.RollCrit());
            int fireRadius = radiusStat.GetRadius();

            Fire fire = new Fire(cell, GridDirection.None, fireDamage, fireRadius);
        }

        public void MoveInDirection(GridDirection direction)
        {
            if (ticksElapsedSinceSpawn < slowUntilTick)
            {
                if (ticksElapsedSinceSpawn < nextAllowedMoveTick)
                    return;

                nextAllowedMoveTick = ticksElapsedSinceSpawn + SlowMoveCooldownTicks;
            }

            if (ticksElapsedSinceSpawn < invertedControlsUntilTick)
            {
                direction = direction.Opposite();
            }

            var arena = GetArena();
            var currentCell = GetCell();

            SetDirection(direction);
            
            if (arena.HasNeighbourCell(currentCell, direction))
            {
                var targetCell = arena.GetCellNeighbour(currentCell, direction);

                MoveToCell(targetCell);
            }
        }

        protected override void CreatePresenter()
        {
            presenter = new PlayerPresenter(this);
            presenter.UpdatePosition(occupiedCell.GetPosition());
            presenter.UpdateDirection(direction);
        }
    }
}

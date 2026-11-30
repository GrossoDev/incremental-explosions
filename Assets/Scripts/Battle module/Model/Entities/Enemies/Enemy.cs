using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Model;

namespace Battle.Model
{
    public abstract class Enemy : Entity
    {
        private const int ProximityCheckIntervalTicks = 5;

        protected int maxHealth;
        protected int remainingHealth;
        protected int valueOnDeath = 20;
        protected int attackRange = 1;
        protected int attackCooldownInTicks = 100;
        private long nextAttackTick;
        private LuckStat luckStat;

        public virtual bool IsBoss => false;

        public event Action BeforeMove;
        public event Action<int> Damaged;

        protected Enemy(Cell cell, GridDirection direction, CollisionHandlerBase collisionHandler, Game game = null)
            : base(cell, direction, collisionHandler)
        {
            this.maxHealth = 10;
            this.remainingHealth = maxHealth;
            this.luckStat = (game ?? Game.Instance).GetStat<LuckStat>();

            RegisterRecurringAction(ProximityCheckIntervalTicks, CheckPlayerInRange);
        }

        private void CheckPlayerInRange()
        {
            if (ticksElapsedSinceSpawn < nextAttackTick)
                return;

            Arena arena = GetArena();
            if (!arena.AreThereAnyEntitiesOfType<Player>())
                return;

            Cell currentCell = GetCell();
            Player player = arena.FindNearestEntity<Player>(currentCell);
            GridPosition enemyPosition = currentCell.GetPosition();
            GridPosition playerPosition = player.GetPosition();

            int distance = Math.Max(
                Math.Abs(playerPosition.X - enemyPosition.X),
                Math.Abs(playerPosition.Y - enemyPosition.Y)
            );

            if (distance <= attackRange && OnPlayerInRange(player))
            {
                nextAttackTick = ticksElapsedSinceSpawn + attackCooldownInTicks;
            }
        }

        protected virtual bool OnPlayerInRange(Player player)
        {
            return false;
        }

        public int GetMaxHealth()
        {
            return maxHealth;
        }

        public int GetRemainingHealth()
        {
            return remainingHealth;
        }

        public float GetHealthRatio()
        {
            return maxHealth > 0 ? (float)remainingHealth / maxHealth : 0f;
        }

        public virtual void Hurt(int damage)
        {
            remainingHealth = Math.Max(0, remainingHealth - damage);
            Damaged?.Invoke(damage);

            if (remainingHealth <= 0)
            {
                Die();
            }
        }

        public override void MoveToCell(Cell targetCell)
        {
            BeforeMove?.Invoke();
            base.MoveToCell(targetCell);
        }

        public void Die()
        {
            DestroyEntity();
            SpawnCoinsAroundCorpse();
        }

        public void MoveInDirection(GridDirection direction)
        {
            var arena = GetArena();
            var currentCell = GetCell();

            SetDirection(direction);
            
            if (arena.HasNeighbourCell(currentCell, direction))
            {   
                var targetCell = arena.GetCellNeighbour(currentCell, direction);

                if (DoesCellHaveEnemies(targetCell))
                    return;

                MoveToCell(targetCell);
            }
        }

        public void MoveTowards(GridPosition targetPosition)
        {
            GridPosition currentPosition = GetPosition();

            int dx = targetPosition.X - currentPosition.X;
            int dy = targetPosition.Y - currentPosition.Y;

            if (Math.Abs(dx) > Math.Abs(dy))
            {
                MoveInDirection(dx > 0 ? GridDirection.Right : GridDirection.Left);
            }
            else
            {
                MoveInDirection(dy > 0 ? GridDirection.Up : GridDirection.Down);
            }
        }

        public void MoveRandomly()
        {
            List<GridDirection> availableDirections = DirectionsWithNoEnemies();
            
            if (availableDirections.Count > 0)
            {
                GridDirection randomDirection = RandomUtils.GetRandomItem(availableDirections);
                MoveInDirection(randomDirection);
            }
        }

        protected bool DoesCellHaveEnemies(Cell cell)
        {
            var enemiesInNeighbourCell = cell.GetEntitiesOfType<Enemy>();
                    
            return enemiesInNeighbourCell.Any();
        }

        protected List<GridDirection> DirectionsWithNoEnemies()
        {
            Arena arena = GetArena();
            Cell currentCell = GetCell();
            List<GridDirection> freeDirections = new List<GridDirection>();
            List<GridDirection> searchDirections = new List<GridDirection>()
            {
                GridDirection.Up,
                GridDirection.Down,
                GridDirection.Left,
                GridDirection.Right
            };

            foreach (var direction in searchDirections)
            {
                if (arena.HasNeighbourCell(currentCell, direction))
                {
                    Cell neighbourCell = arena.GetCellNeighbour(currentCell, direction);
                    
                    if (!DoesCellHaveEnemies(neighbourCell))
                        freeDirections.Add(direction);
                }
            }

            return freeDirections;
        }

        protected void SpawnCoinsAroundCorpse()
        {
            Arena arena = GetArena();
            Cell centerCell = GetCell();
            IEnumerator<Cell> cellSpiral = arena.SpiralAroundCell(centerCell);

            int spawnedCoins = 0;
            int amountOfCoinsToSpawn = (int)(valueOnDeath * luckStat.RollCoinMultiply() / 10f);

            while (spawnedCoins < amountOfCoinsToSpawn)
            {
                bool spiralHasMoreCells = cellSpiral.MoveNext();
                Cell cell = cellSpiral.Current;
                bool cellHasCoin = cell.GetEntitiesOfType<Coin>().Any();
                
                if (!cellHasCoin)
                {
                    new Coin(cell, GridDirection.Up);
                    spawnedCoins++;
                }

                if (!spiralHasMoreCells)
                    break;
            }
        }
    }
}

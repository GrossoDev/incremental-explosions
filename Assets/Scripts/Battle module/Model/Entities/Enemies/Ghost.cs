namespace Battle.Model
{
    public class Ghost : Enemy
    {
        private int ticksBetweenMoves = 22;

        public Ghost(Cell cell, GridDirection direction) : base(cell, direction, new GhostCollisionHandler())
        {
            this.maxHealth = 25;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 40;

            RegisterRecurringAction(ticksBetweenMoves, MoveTowardsCoin);
        }

        public void CollectedCoin(int value)
        {
            this.valueOnDeath += value / 2;
        }

        private void MoveTowardsCoin()
        {
            Arena arena = GetArena();
            Cell currentCell = GetCell();

            if (arena.AreThereAnyEntitiesOfType<Coin>())
            {
                Coin coin = arena.FindNearestEntity<Coin>(currentCell);
                GridPosition coinPosition = coin.GetPosition();

                MoveTowards(coinPosition);
            }
            else
            {
                MoveRandomly();
            }
        }
    }
}


namespace Battle.Model
{
    public class AlienGrunt : Enemy
    {
        private int ticksBetweenMoves = 30;
        private int coinsToSteal = 10;

        public AlienGrunt(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 35;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 350;
            this.attackCooldownInTicks = 100;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.LoseCoins(coinsToSteal);
            return true;
        }
    }
}

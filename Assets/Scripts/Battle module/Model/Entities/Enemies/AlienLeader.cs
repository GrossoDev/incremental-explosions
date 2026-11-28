namespace Battle.Model
{
    public class AlienLeader : Enemy
    {
        private int ticksBetweenMoves = 25;
        private int coinsToSteal = 50;

        public AlienLeader(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 60;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 450;
            this.attackCooldownInTicks = 125;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.LoseCoins(coinsToSteal);
            return true;
        }
    }
}

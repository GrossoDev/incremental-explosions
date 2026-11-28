namespace Battle.Model
{
    public class Orc : Enemy
    {
        private int ticksBetweenMoves = 60;
        private int slowDurationInTicks = 100;

        public Orc(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 30;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 150;
            this.attackCooldownInTicks = 125;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.ApplySlow(slowDurationInTicks);
            return true;
        }
    }
}

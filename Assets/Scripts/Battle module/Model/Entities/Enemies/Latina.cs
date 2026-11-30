namespace Battle.Model
{
    public class Latina : Enemy
    {
        private int ticksBetweenMoves = 30;
        private int invertControlsDurationInTicks = 250;

        public override bool IsBoss => true;

        public Latina(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 300;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 0;
            this.attackRange = 2;
            this.attackCooldownInTicks = 300;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.InvertControls(invertControlsDurationInTicks);
            return true;
        }
    }
}

namespace Battle.Model
{
    public class WereWolf : Enemy
    {
        private int ticksBetweenMoves = 15;
        private int torchExtinguishDurationInTicks = 150;

        public WereWolf(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 20;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 220;
            this.attackCooldownInTicks = 150;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.ExtinguishTorch(torchExtinguishDurationInTicks);
            return true;
        }
    }
}

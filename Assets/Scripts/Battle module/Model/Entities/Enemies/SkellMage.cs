namespace Battle.Model
{
    public class SkellMage : Enemy
    {
        private int ticksBetweenMoves = 35;
        private int teleportDistance = 4;

        public SkellMage(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 15;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 180;
            this.attackCooldownInTicks = 150;

            RegisterRecurringAction(ticksBetweenMoves, MoveRandomly);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.TeleportRandomly(teleportDistance);
            return true;
        }
    }
}

namespace Battle.Model
{
    public class Minotaur : Enemy
    {
        private int ticksBetweenMoves = 50;
        private int stunDurationInTicks = 50;

        public Minotaur(Cell cell, GridDirection direction) : base(cell, direction, new EnemyCollisionHandler())
        {
            this.maxHealth = 140;
            this.remainingHealth = maxHealth;
            this.valueOnDeath = 120;
            this.attackCooldownInTicks = 175;

            RegisterRecurringAction(ticksBetweenMoves, MoveTowardsPlayer);
        }

        protected override bool OnPlayerInRange(Player player)
        {
            player.ApplyStun(stunDurationInTicks);
            return true;
        }

        private void MoveTowardsPlayer()
        {
            Arena arena = GetArena();
            if (!arena.AreThereAnyEntitiesOfType<Player>())
            {
                MoveRandomly();
                return;
            }

            Player player = arena.FindNearestEntity<Player>(GetCell());
            MoveTowards(player.GetPosition());
        }
    }
}


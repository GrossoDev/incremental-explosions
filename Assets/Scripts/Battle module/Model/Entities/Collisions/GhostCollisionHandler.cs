namespace Battle.Model
{
    public class GhostCollisionHandler : EnemyCollisionHandler
    {
        public void HandleCollision(Ghost ghost, Coin coin)
        {
            int value = coin.GetValue();
            ghost.CollectedCoin(value);
            coin.DestroyEntity();
        }
    }
}


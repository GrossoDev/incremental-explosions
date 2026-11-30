using System;
using Shared.Model;

namespace Shop.Presentation
{
    public class ShopPresenter
    {
        private readonly Game game;

        public ShopPresenter(Game game = null)
        {
            this.game = game ?? Game.Instance;
        }

        public int GetCoins()
        {
            return game.GetTotalCoins();
        }

        public void AdvanceLevel()
        {
            int currentLevel = game.GetCurrentLevel();

            game.SetCurrentLevel(currentLevel + 1);
        }
    }
}
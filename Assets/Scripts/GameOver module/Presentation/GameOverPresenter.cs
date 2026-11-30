using Shared.Model;
using GameOver.View;

namespace GameOver.Presentation
{
    public class GameOverPresenter
    {
        private readonly GameOverView view;
        private readonly Game game;

        public GameOverPresenter(GameOverView view, Game game = null)
        {
            this.view = view;
            this.game = game ?? Game.Instance;
        }

        public void Initialize()
        {
            bool isVictory = game.IsVictory();
            view.ShowResult(isVictory);
        }

        public void OnPlayAgain()
        {
            game.NewGame();
            view.NavigateToBattle();
        }

        public void OnBackToMenu()
        {
            view.NavigateToMainMenu();
        }
    }
}


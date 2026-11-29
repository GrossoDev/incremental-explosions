using Shared.Model;
using GameOver.View;

namespace GameOver.Presentation
{
    public class GameOverPresenter
    {
        private readonly GameOverView view;

        public GameOverPresenter(GameOverView view)
        {
            this.view = view;
        }

        public void Initialize()
        {
            bool isVictory = Game.Instance.IsVictory();
            view.ShowResult(isVictory);
        }

        public void OnPlayAgain()
        {
            Game.Instance.NewGame();
            view.NavigateToBattle();
        }

        public void OnBackToMenu()
        {
            view.NavigateToMainMenu();
        }
    }
}


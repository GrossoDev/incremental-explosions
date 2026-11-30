using System;
using MainMenu.View;
using Shared.Presentation;

namespace MainMenu.Presentation
{
    public class MainMenuPresenter
    {
        private readonly MainMenuView view;
        private readonly GamePresenter gamePresenter;

        public MainMenuPresenter(MainMenuView view, GamePresenter gamePresenter)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.gamePresenter = gamePresenter ?? throw new ArgumentNullException(nameof(gamePresenter));
        }

        public void Initialize()
        {
            view.SetLoadButtonInteractable(gamePresenter.DoesSavedGameExist());
        }

        public void OnStartNewGame()
        {
            gamePresenter.StartNewGame();
            view.NavigateToNextScene();
        }

        public void OnLoadGame()
        {
            gamePresenter.LoadGame();
            view.NavigateToNextScene();
        }
    }
}

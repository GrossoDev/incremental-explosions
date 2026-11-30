using MainMenu.Presentation;
using Shared.View;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu.View
{
    [RequireComponent(typeof(SceneSwitcher))]
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button loadGameButton;

        private SceneSwitcher sceneSwitcher;
        private MainMenuPresenter presenter;

        public void Start()
        {
            sceneSwitcher = GetComponent<SceneSwitcher>();
            Application.targetFrameRate = 300;

            presenter = new MainMenuPresenter(this, GameView.Instance.GetPresenter());
            presenter.Initialize();
        }

        public void SetLoadButtonInteractable(bool interactable)
        {
            loadGameButton.interactable = interactable;
        }

        public void NavigateToNextScene()
        {
            sceneSwitcher.SwitchToNext();
        }

        public void OnStartNewGame()
        {
            presenter.OnStartNewGame();
        }

        public void OnLoadGame()
        {
            presenter.OnLoadGame();
        }
    }
}
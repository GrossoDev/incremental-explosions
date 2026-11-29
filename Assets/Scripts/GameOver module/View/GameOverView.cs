using GameOver.Presentation;
using Shared.View;
using TMPro;
using UnityEngine;

namespace GameOver.View
{
    [RequireComponent(typeof(SceneSwitcher))]
    public class GameOverView : MonoBehaviour
    {
        [Header("UI elements")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;

        [Header("Messages")]
        [SerializeField] private LocalizedText victoryTitle;
        [SerializeField] private LocalizedText victoryMessage;
        [SerializeField] private LocalizedText defeatTitle;
        [SerializeField] private LocalizedText defeatMessage;

        [Header("Navigation")]
        [SerializeField] private SceneField mainMenuScene;
        [SerializeField] private SceneField battleScene;

        private SceneSwitcher sceneSwitcher;
        private GameOverPresenter presenter;

        private void Start()
        {
            sceneSwitcher = GetComponent<SceneSwitcher>();
            presenter = new GameOverPresenter(this);
            presenter.Initialize();
        }

        public void ShowResult(bool isVictory)
        {
            if (titleText != null)
                titleText.text = (isVictory ? victoryTitle : defeatTitle).Get();

            if (messageText != null)
                messageText.text = (isVictory ? victoryMessage : defeatMessage).Get();
        }

        public void OnPlayAgainClicked()
        {
            presenter.OnPlayAgain();
        }

        public void OnBackToMenuClicked()
        {
            presenter.OnBackToMenu();
        }

        public void NavigateToBattle()
        {
            Time.timeScale = 1f;
            sceneSwitcher.SwitchTo(battleScene);
        }

        public void NavigateToMainMenu()
        {
            Time.timeScale = 1f;
            sceneSwitcher.SwitchTo(mainMenuScene);
        }
    }
}
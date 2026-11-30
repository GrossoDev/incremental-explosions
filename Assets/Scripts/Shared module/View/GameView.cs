using Shared.Presentation;
using UnityEngine;

namespace Shared.View
{
    public class GameView : MonoBehaviour
    {
        protected GamePresenter gamePresenter;

        public static GameView Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            gamePresenter = new GamePresenter(new PlayerPrefsSaveStorage());
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void StartNewGame()
        {
            gamePresenter.StartNewGame();
        }

        public void LoadGame()
        {
            gamePresenter.LoadGame();
        }

        public void SaveGame()
        {
            gamePresenter.SaveGame();
        }

        public void DeleteSavedGame()
        {
            gamePresenter.DeleteSavedGame();
        }

        public bool DoesSavedGameExist()
        {
            return gamePresenter.DoesSavedGameExist();
        }

        public GamePresenter GetPresenter()
        {
            return gamePresenter;
        }
    }
}
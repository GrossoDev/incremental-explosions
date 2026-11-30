using System;
using Shared.Model;

namespace Shared.Presentation
{
    public class GamePresenter
    {
        private readonly Game model;
        private readonly ISaveStorage saveStorage;

        public GamePresenter(ISaveStorage saveStorage = null, Game model = null)
        {
            this.model = model ?? Game.Instance;
            this.saveStorage = saveStorage;
        }

        public int GetBattleCoins()
        {
            return model.GetBattleCoins();
        }

        public void SetBattleCoins(int amount)
        {
            model.SetBattleCoins(amount);
        }

        public int GetTotalCoins()
        {
            return model.GetTotalCoins();
        }

        public void SetTotalCoins(int amount)
        {
            model.SetTotalCoins(amount);
        }

        public int GetCurrentLevel()
        {
            return model.GetCurrentLevel();
        }

        public void SetCurrentLevel(int level)
        {
            model.SetCurrentLevel(level);
        }

        public int GetNextTax()
        {
            return model.GetNextTax();
        }

        public void SetNextTax(int amount)
        {
            model.SetNextTax(amount);
        }

        public void StartNewGame()
        {
            model.NewGame();
        }

        public string Serialize()
        {
            return model.Serialize();
        }

        public void Deserialize(string serializedGame)
        {
            model.Deserialize(serializedGame);
        }

        public void SaveGame()
        {
            EnsureSaveStorage();
            saveStorage.Save(Serialize());
        }

        public void LoadGame()
        {
            EnsureSaveStorage();
            Deserialize(saveStorage.Load());
        }

        public void DeleteSavedGame()
        {
            EnsureSaveStorage();
            saveStorage.Delete();
        }

        public bool DoesSavedGameExist()
        {
            return saveStorage != null && saveStorage.Exists();
        }

        private void EnsureSaveStorage()
        {
            if (saveStorage == null)
                throw new InvalidOperationException("No ISaveStorage configured in GamePresenter.");
        }
    }
}
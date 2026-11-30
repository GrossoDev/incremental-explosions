using Shared.Model;
using UnityEngine;

namespace Shared.View
{
    public class PlayerPrefsSaveStorage : ISaveStorage
    {
        private const string PlayerPrefsSaveKey = "savefile";

        public void Save(string data)
        {
            PlayerPrefs.SetString(PlayerPrefsSaveKey, data);
            PlayerPrefs.Save();
        }

        public string Load()
        {
            return PlayerPrefs.GetString(PlayerPrefsSaveKey);
        }

        public void Delete()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsSaveKey);
            PlayerPrefs.Save();
        }

        public bool Exists()
        {
            return PlayerPrefs.HasKey(PlayerPrefsSaveKey);
        }
    }
}

using UnityEngine;

namespace Fateplay.Core
{
    public static class ProfileStore
    {
        private const string Key = "FATEPLAY_PROFILE_V1";

        public static PlayerProfile LoadOrCreate()
        {
            if (!PlayerPrefs.HasKey(Key))
            {
                var fresh = new PlayerProfile();
                Save(fresh);
                return fresh;
            }

            var json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json))
            {
                var fresh = new PlayerProfile();
                Save(fresh);
                return fresh;
            }

            try
            {
                return JsonUtility.FromJson<PlayerProfile>(json) ?? new PlayerProfile();
            }
            catch
            {
                // If schema changes later and old json breaks, you won't brick the app
                var fresh = new PlayerProfile();
                Save(fresh);
                return fresh;
            }
        }

        public static void Save(PlayerProfile profile)
        {
            var json = JsonUtility.ToJson(profile);
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }

        public static void Wipe()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
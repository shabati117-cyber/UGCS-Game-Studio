using UnityEngine;

namespace UGCS.Settings
{
    /// <summary>Small versioned JSON settings store using PlayerPrefs.</summary>
    public static class UGCSSettingsService
    {
        private const string StorageKey = "UGCS.GameSettings.v1";

        public static UGCSGameSettings Load()
        {
            if (!PlayerPrefs.HasKey(StorageKey)) return new UGCSGameSettings();
            try
            {
                var json = PlayerPrefs.GetString(StorageKey, string.Empty);
                var settings = JsonUtility.FromJson<UGCSGameSettings>(json);
                return settings != null && settings.schemaVersion == 1
                    ? Normalize(settings)
                    : new UGCSGameSettings();
            }
            catch
            {
                return new UGCSGameSettings();
            }
        }

        public static bool Save(UGCSGameSettings settings)
        {
            if (settings == null) return false;
            Normalize(settings);
            try
            {
                PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(settings));
                PlayerPrefs.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(StorageKey);
            PlayerPrefs.Save();
        }

        private static UGCSGameSettings Normalize(UGCSGameSettings settings)
        {
            if (settings.audio == null) settings.audio = new UGCSAudioSettings();
            if (settings.controls == null) settings.controls = new UGCSControlSettings();
            settings.controls.sensitivity = Mathf.Clamp(settings.controls.sensitivity, 0.1f, 3f);
            settings.audio.master = Mathf.Clamp01(settings.audio.master);
            settings.audio.music = Mathf.Clamp01(settings.audio.music);
            settings.audio.effects = Mathf.Clamp01(settings.audio.effects);
            return settings;
        }
    }
}
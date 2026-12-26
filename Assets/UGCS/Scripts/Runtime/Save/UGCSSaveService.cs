using System;
using System.IO;
using UnityEngine;

namespace UGCS.Save
{
    /// <summary>Small JSON save helper. Save data types must be serializable by JsonUtility.</summary>
    public static class UGCSSaveService
    {
        private const int CurrentFormatVersion = 1;

        [Serializable]
        private sealed class SaveEnvelope
        {
            public int formatVersion = CurrentFormatVersion;
            public string payload;
        }

        public static UGCSSaveResult Save<T>(string slot, T data)
        {
            if (!IsValidSlot(slot))
                return new UGCSSaveResult(false, "Save slot name is invalid.");

            string path = GetPath(slot);
            string temporaryPath = path + ".tmp";

            try
            {
                var envelope = new SaveEnvelope { payload = JsonUtility.ToJson(data) };
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(envelope, true));

                if (File.Exists(path))
                    File.Copy(path, path + ".bak", true);

                if (File.Exists(path))
                    File.Delete(path);

                File.Move(temporaryPath, path);
                return new UGCSSaveResult(true, "Save completed.");
            }
            catch (Exception exception)
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);

                Debug.LogError("[UGCS] Save failed: " + exception.Message);
                return new UGCSSaveResult(false, "Save failed: " + exception.Message);
            }
        }

        public static bool TryLoad<T>(string slot, out T data, out string message)
        {
            data = default(T);
            message = string.Empty;

            if (!IsValidSlot(slot))
            {
                message = "Save slot name is invalid.";
                return false;
            }

            try
            {
                string path = GetPath(slot);
                if (!File.Exists(path))
                {
                    message = "Save file does not exist.";
                    return false;
                }

                var envelope = JsonUtility.FromJson<SaveEnvelope>(File.ReadAllText(path));
                if (envelope == null || envelope.formatVersion != CurrentFormatVersion ||
                    string.IsNullOrEmpty(envelope.payload))
                {
                    message = "Save format is unsupported or damaged.";
                    return false;
                }

                data = JsonUtility.FromJson<T>(envelope.payload);
                message = "Load completed.";
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("[UGCS] Load failed: " + exception.Message);
                message = "Load failed: " + exception.Message;
                return false;
            }
        }

        private static string GetPath(string slot)
        {
            return Path.Combine(Application.persistentDataPath, "ugcs_" + slot + ".json");
        }

        private static bool IsValidSlot(string slot)
        {
            if (string.IsNullOrWhiteSpace(slot) || slot.Length > 32)
                return false;

            foreach (char character in slot)
            {
                if (!char.IsLetterOrDigit(character) && character != '_' && character != '-')
                    return false;
            }

            return true;
        }
    }
}

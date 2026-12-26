using System;
using UnityEngine;

namespace UGCS.Settings
{
    [Serializable]
    public sealed class UGCSControlSettings
    {
        public string steeringMode = "wheel";
        [Range(0.1f, 3f)] public float sensitivity = 1f;
        public bool invertLook;
        public bool vibration = true;
    }

    [Serializable]
    public sealed class UGCSAudioSettings
    {
        [Range(0f, 1f)] public float master = 1f;
        [Range(0f, 1f)] public float music = 0.8f;
        [Range(0f, 1f)] public float effects = 1f;
    }

    [Serializable]
    public sealed class UGCSGameSettings
    {
        public int schemaVersion = 1;
        public string qualityPreset = "auto";
        public UGCSAudioSettings audio = new UGCSAudioSettings();
        public UGCSControlSettings controls = new UGCSControlSettings();
        public string cameraMode = "third_person";
    }
}
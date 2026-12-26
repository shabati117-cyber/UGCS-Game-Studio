using UnityEngine;

namespace UGCS.Core
{
    /// <summary>Read-only identity and version information for the UGCS runtime.</summary>
    [CreateAssetMenu(fileName = "UGCSProjectInfo", menuName = "UGCS/Project Info")]
    public sealed class UGCSProjectInfo : ScriptableObject
    {
        [SerializeField] private string studioName = "UNIVERSAL GAME CREATOR STUDIO";
        [SerializeField] private string studioVersion = "0.1.0";
        [SerializeField] private string gameTitle = "New UGCS Game";

        public string StudioName => studioName;
        public string StudioVersion => studioVersion;
        public string GameTitle => gameTitle;
    }
}

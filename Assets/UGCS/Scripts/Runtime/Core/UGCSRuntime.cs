using UnityEngine;

namespace UGCS.Core
{
    /// <summary>Minimal runtime entry point. Attach once to the bootstrap scene.</summary>
    [DisallowMultipleComponent]
    public sealed class UGCSRuntime : MonoBehaviour
    {
        private static UGCSRuntime instance;
        public static UGCSRuntime Instance => instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[UGCS] Runtime initialized.");
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }
}

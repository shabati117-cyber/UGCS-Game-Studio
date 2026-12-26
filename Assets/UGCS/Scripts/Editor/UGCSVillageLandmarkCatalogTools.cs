using UGCS.World;
using UnityEditor;
using UnityEngine;

namespace UGCS.Editor
{
    public static class UGCSVillageLandmarkCatalogTools
    {
        [MenuItem("Assets/Create/UGCS/Village Landmark Catalog", false, 221)]
        private static void CreateCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<UGCSVillageLandmarkCatalog>();
            if (!AssetDatabase.IsValidFolder("Assets/Game"))
                AssetDatabase.CreateFolder("Assets", "Game");
            if (!AssetDatabase.IsValidFolder("Assets/Game/World"))
                AssetDatabase.CreateFolder("Assets/Game", "World");

            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Game/World/VillageLandmarks.asset");
            AssetDatabase.CreateAsset(catalog, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = catalog;
            EditorGUIUtility.PingObject(catalog);
        }

        [MenuItem("Tools/UGCS/Validate Selected Village Landmark Catalog")]
        private static void ValidateSelectedCatalog()
        {
            var catalog = Selection.activeObject as UGCSVillageLandmarkCatalog;
            if (catalog == null)
            {
                Debug.LogError("[UGCS] Select a Village Landmark Catalog asset first.");
                return;
            }

            bool valid = catalog.Validate(out string report);
            if (valid) Debug.Log("[UGCS] " + report, catalog);
            else Debug.LogError("[UGCS] Landmark catalog is not production-ready:\n" + report, catalog);
        }
    }
}

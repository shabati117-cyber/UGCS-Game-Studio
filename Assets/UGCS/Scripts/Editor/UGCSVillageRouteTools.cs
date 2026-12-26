using UGCS.World;
using UnityEditor;
using UnityEngine;

namespace UGCS.Editor
{
    public static class UGCSVillageRouteTools
    {
        [MenuItem("Assets/Create/UGCS/Village Route Definition", false, 220)]
        private static void CreateRouteAsset()
        {
            var route = ScriptableObject.CreateInstance<UGCSVillageRouteDefinition>();
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Game/World/VillageRoute.asset");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            AssetDatabase.CreateAsset(route, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = route;
            EditorGUIUtility.PingObject(route);
        }

        [MenuItem("Tools/UGCS/Validate Selected Village Route")]
        private static void ValidateSelectedRoute()
        {
            var route = Selection.activeObject as UGCSVillageRouteDefinition;
            if (route == null)
            {
                Debug.LogError("[UGCS] Select a Village Route Definition asset first.");
                return;
            }

            bool valid = route.Validate(out string report);
            if (valid) Debug.Log("[UGCS] " + report, route);
            else Debug.LogError("[UGCS] Village route is not production-ready:\n" + report, route);
        }
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UGCS.Editor
{
    /// <summary>Creates a minimal UGCS project identity asset through the Unity Editor.</summary>
    public static class UGCSProjectWizard
    {
        [MenuItem("UGCS/Project/Create Project Info Asset")]
        public static void CreateProjectInfo()
        {
            const string folder = "Assets/Game/Settings";
            if (!AssetDatabase.IsValidFolder("Assets/Game"))
                AssetDatabase.CreateFolder("Assets", "Game");
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Game", "Settings");

            var existing = AssetDatabase.LoadAssetAtPath<UGCS.Core.UGCSProjectInfo>(
                folder + "/UGCSProjectInfo.asset");
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                return;
            }

            var asset = ScriptableObject.CreateInstance<UGCS.Core.UGCSProjectInfo>();
            AssetDatabase.CreateAsset(asset, folder + "/UGCSProjectInfo.asset");
            AssetDatabase.SaveAssets();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }
    }
}

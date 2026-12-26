using UnityEditor;
using UnityEngine;

namespace UGCS.Editor
{
    /// <summary>
    /// Imports an authored grayscale heightmap into Unity Terrain.
    /// No procedural or guessed village terrain is generated.
    /// </summary>
    public static class UGCSVillageHeightmapTerrainImporter
    {
        [MenuItem("Assets/UGCS/Import Selected Texture As Village Heightmap", true)]
        private static bool ValidateImport()
        {
            return Selection.activeObject is Texture2D;
        }

        [MenuItem("Assets/UGCS/Import Selected Texture As Village Heightmap", false, 30)]
        private static void ImportSelectedTexture()
        {
            Texture2D heightmap = Selection.activeObject as Texture2D;
            if (heightmap == null)
            {
                Debug.LogError("[UGCS] Select a grayscale heightmap texture first.");
                return;
            }

            string assetPath = AssetDatabase.GetAssetPath(heightmap);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("[UGCS] The selected texture is not a standard imported image asset.");
                return;
            }

            if (!importer.isReadable)
            {
                Debug.LogError("[UGCS] Enable Read/Write in the texture import settings, click Apply, then run the importer again.");
                Selection.activeObject = heightmap;
                EditorGUIUtility.PingObject(heightmap);
                return;
            }

            if (heightmap.width != heightmap.height || heightmap.width < 33)
            {
                Debug.LogError("[UGCS] Use a square heightmap of at least 33 x 33 pixels.");
                return;
            }

            int resolution = Mathf.Clamp(Mathf.NextPowerOfTwo(heightmap.width - 1) + 1, 33, 4097);
            if (resolution != heightmap.width)
            {
                Debug.LogError("[UGCS] Heightmap dimensions must be 2^n + 1 (for example 513 x 513 or 1025 x 1025).");
                return;
            }

            string folder = "Assets/Game/World";
            if (!AssetDatabase.IsValidFolder("Assets/Game"))
                AssetDatabase.CreateFolder("Assets", "Game");
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Game", "World");

            var terrainData = new TerrainData
            {
                heightmapResolution = resolution,
                size = new Vector3(1000f, 250f, 1000f)
            };

            float[,] heights = new float[resolution, resolution];
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    Color pixel = heightmap.GetPixel(x, y);
                    heights[y, x] = pixel.grayscale;
                }
            }

            terrainData.SetHeights(0, 0, heights);
            string dataPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/VillageTerrainData.asset");
            AssetDatabase.CreateAsset(terrainData, dataPath);

            GameObject terrainObject = Terrain.CreateTerrainGameObject(terrainData);
            terrainObject.name = "Village_Terrain_From_Authored_Heightmap";
            Undo.RegisterCreatedObjectUndo(terrainObject, "Create Village Terrain");
            Selection.activeGameObject = terrainObject;

            AssetDatabase.SaveAssets();
            EditorGUIUtility.PingObject(terrainData);
            Debug.Log("[UGCS] Imported authored heightmap into Unity Terrain. Verify orientation, vertical scale, and north/south slopes against the real reference before placing roads or buildings.", terrainObject);
        }
    }
}

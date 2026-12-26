using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGCS.World
{
    [CreateAssetMenu(fileName = "VillageLandmarks", menuName = "UGCS/World/Village Landmark Catalog")]
    public sealed class UGCSVillageLandmarkCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class LandmarkAsset
        {
            public UGCSVillageRouteDefinition.LandmarkKind kind;
            public string displayName;
            public GameObject prefab;
            public Vector3 defaultLocalEulerAngles;
            public Vector3 defaultLocalScale = Vector3.one;
            [TextArea] public string assetNotes;
        }

        public List<LandmarkAsset> assets = new List<LandmarkAsset>();

        public bool TryGet(UGCSVillageRouteDefinition.LandmarkKind kind, out LandmarkAsset asset)
        {
            asset = assets.Find(item => item != null && item.kind == kind && item.prefab != null);
            return asset != null;
        }

        public bool Validate(out string report)
        {
            var issues = new List<string>();
            var seen = new HashSet<UGCSVillageRouteDefinition.LandmarkKind>();

            if (assets == null || assets.Count == 0)
                issues.Add("Catalog is empty. Add authored 3D prefabs; primitive placeholders are not final assets.");
            else
            {
                for (int i = 0; i < assets.Count; i++)
                {
                    LandmarkAsset item = assets[i];
                    if (item == null)
                    {
                        issues.Add("Catalog entry " + i + " is null.");
                        continue;
                    }
                    if (!seen.Add(item.kind))
                        issues.Add("Duplicate catalog kind: " + item.kind + ".");
                    if (item.prefab == null)
                    {
                        issues.Add("Missing prefab for " + item.kind + ".");
                        continue;
                    }

                    int meshCount = item.prefab.GetComponentsInChildren<MeshRenderer>(true).Length +
                                    item.prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length;
                    if (meshCount == 0)
                        issues.Add("Prefab '" + item.prefab.name + "' has no visible mesh renderers.");
                    if (item.defaultLocalScale.x <= 0f || item.defaultLocalScale.y <= 0f || item.defaultLocalScale.z <= 0f)
                        issues.Add("Prefab '" + item.prefab.name + "' has a non-positive scale component.");
                }
            }

            report = issues.Count == 0
                ? "Landmark catalog structure passed. Review model quality, scale, materials, collisions, and mobile performance in Unity."
                : string.Join("\n", issues);
            return issues.Count == 0;
        }
    }
}

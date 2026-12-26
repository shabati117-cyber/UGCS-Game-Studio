using System.Collections.Generic;
using UnityEngine;

namespace UGCS.World
{
    /// <summary>
    /// Places only authored prefabs referenced by the route and landmark catalog.
    /// It never substitutes cubes, capsules, or other primitive stand-ins.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVillageLandmarkPlacer : MonoBehaviour
    {
        [SerializeField] private UGCSVillageRouteDefinition route;
        [SerializeField] private UGCSVillageLandmarkCatalog catalog;
        [SerializeField] private Transform placementRoot;
        [SerializeField] private bool alignToTerrain = true;
        [SerializeField] private LayerMask terrainMask = ~0;
        [SerializeField, Min(1f)] private float terrainRaycastHeight = 500f;
        [SerializeField, Min(1f)] private float terrainRaycastDistance = 1200f;

        [ContextMenu("Place Authored Village Landmarks")]
        public void PlaceAuthoredLandmarks()
        {
            if (route == null || catalog == null)
            {
                Debug.LogError("[UGCS] Assign both route definition and landmark catalog.", this);
                return;
            }

            if (!route.Validate(out string routeReport))
            {
                Debug.LogError("[UGCS] Route validation failed.\n" + routeReport, this);
                return;
            }

            if (!catalog.Validate(out string catalogReport))
            {
                Debug.LogError("[UGCS] Landmark catalog validation failed.\n" + catalogReport, this);
                return;
            }

            Transform root = placementRoot != null ? placementRoot : transform;
            Transform generated = root.Find("UGCS_Generated_Landmarks");
            if (generated == null)
            {
                var generatedObject = new GameObject("UGCS_Generated_Landmarks");
                generated = generatedObject.transform;
                generated.SetParent(root, false);
            }
            else
            {
                for (int i = generated.childCount - 1; i >= 0; i--)
                {
                    GameObject oldChild = generated.GetChild(i).gameObject;
                    if (Application.isPlaying) Destroy(oldChild);
                    else DestroyImmediate(oldChild);
                }
            }

            int placed = 0;
            int missing = 0;

            foreach (UGCSVillageRouteDefinition.Landmark landmark in route.landmarks)
            {
                if (!catalog.TryGet(landmark.kind, out UGCSVillageLandmarkCatalog.LandmarkAsset asset))
                {
                    Debug.LogWarning("[UGCS] No authored prefab assigned for landmark '" + landmark.landmarkName +
                                     "' (" + landmark.kind + "). It was skipped, not replaced with a primitive.", this);
                    missing++;
                    continue;
                }

                Vector3 worldPosition = root.TransformPoint(landmark.localPosition);
                if (alignToTerrain && Physics.Raycast(worldPosition + Vector3.up * terrainRaycastHeight,
                    Vector3.down, out RaycastHit hit, terrainRaycastDistance, terrainMask,
                    QueryTriggerInteraction.Ignore))
                {
                    worldPosition = hit.point;
                }

                GameObject instance = Instantiate(asset.prefab, worldPosition,
                    root.rotation * Quaternion.Euler(asset.defaultLocalEulerAngles), generated);
                instance.name = string.IsNullOrWhiteSpace(landmark.landmarkName)
                    ? asset.displayName : landmark.landmarkName;
                instance.transform.localScale = Vector3.Scale(instance.transform.localScale, asset.defaultLocalScale);
                placed++;
            }

            Debug.Log("[UGCS] Landmark placement finished. Placed: " + placed + ", skipped without matching authored prefabs: " +
                      missing + ". Inspect every placement and collision in the Unity scene.", this);
        }
    }
}

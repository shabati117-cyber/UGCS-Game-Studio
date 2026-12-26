using System.Collections.Generic;
using UGCS.Vehicle;
using UnityEditor;
using UnityEngine;

namespace UGCS.Editor
{
    /// <summary>
    /// Rejects placeholder vehicle prefabs before they are treated as production-ready.
    /// This validates structure only; visual review and in-game testing remain required.
    /// </summary>
    public static class UGCSVehiclePrefabQualityGate
    {
        [MenuItem("GameObject/UGCS/Validate Selected Vehicle Prefab", false, 40)]
        private static void ValidateSelectedVehicle()
        {
            GameObject root = Selection.activeGameObject;
            if (root == null)
            {
                Debug.LogError("[UGCS] Select a vehicle prefab or its root GameObject first.");
                return;
            }

            var errors = new List<string>();
            var warnings = new List<string>();

            if (root.GetComponent<Rigidbody>() == null)
                errors.Add("Missing Rigidbody on the vehicle root.");
            if (root.GetComponent<UGCSArcadeVehicleController>() == null)
                errors.Add("Missing UGCSArcadeVehicleController on the vehicle root.");
            if (root.GetComponent<UGCSVehicleAppearance>() == null)
                warnings.Add("Missing UGCSVehicleAppearance; body/roof/livery customization will not be available.");

            Transform exterior = FindChild(root.transform, "Camera_Exterior");
            Transform interior = FindChild(root.transform, "Camera_Interior");
            if (exterior == null)
                errors.Add("Missing authored Camera_Exterior anchor.");
            if (interior == null)
                errors.Add("Missing authored Camera_Interior anchor; do not claim a usable cockpit view.");

            MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            SkinnedMeshRenderer[] skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (renderers.Length + skinned.Length < 5)
                errors.Add("Too few mesh renderers for a detailed vehicle; placeholder geometry is not accepted.");

            WheelCollider[] wheels = root.GetComponentsInChildren<WheelCollider>(true);
            if (wheels.Length < 4)
                warnings.Add("Fewer than four WheelColliders. The current arcade controller is not a wheel-physics simulation.");

            Report(root.name, errors, warnings);
        }

        private static Transform FindChild(Transform root, string exactName)
        {
            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform item in all)
                if (item.name == exactName)
                    return item;
            return null;
        }

        private static void Report(string vehicleName, List<string> errors, List<string> warnings)
        {
            if (errors.Count == 0 && warnings.Count == 0)
            {
                Debug.Log("[UGCS] Structural vehicle checks passed for '" + vehicleName +
                          "'. Visual inspection and device testing are still required.");
                return;
            }

            foreach (string warning in warnings)
                Debug.LogWarning("[UGCS] " + vehicleName + ": " + warning);
            foreach (string error in errors)
                Debug.LogError("[UGCS] " + vehicleName + ": " + error);

            Debug.Log("[UGCS] Vehicle quality gate: " + errors.Count + " error(s), " +
                      warnings.Count + " warning(s). A vehicle with errors is not production-ready.");
        }
    }
}

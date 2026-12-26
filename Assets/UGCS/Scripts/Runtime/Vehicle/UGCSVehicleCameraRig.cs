using UGCS.Settings;
using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>
    /// Switches a camera between authored exterior and cabin anchor transforms.
    /// Assign both anchors on the actual vehicle prefab; no vehicle geometry is generated here.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVehicleCameraRig : MonoBehaviour
    {
        public enum ViewMode { Exterior, Interior }

        [Header("Vehicle camera anchors")]
        [SerializeField] private Transform exteriorAnchor;
        [SerializeField] private Transform interiorAnchor;
        [SerializeField] private ViewMode defaultMode = ViewMode.Exterior;

        [Header("Transition")]
        [SerializeField, Min(0f)] private float positionSharpness = 7f;
        [SerializeField, Min(0f)] private float rotationSharpness = 9f;
        [SerializeField] private bool persistMode = true;

        private ViewMode currentMode;
        private bool initialized;

        public ViewMode CurrentMode => currentMode;
        public bool CanUseInterior => interiorAnchor != null;
        public bool CanUseExterior => exteriorAnchor != null;

        public void BindVehicleAnchors(Transform vehicleRoot)
        {
            if (vehicleRoot == null)
            {
                exteriorAnchor = null;
                interiorAnchor = null;
                initialized = false;
                return;
            }
            exteriorAnchor = FindChildRecursive(vehicleRoot, "Camera_Exterior");
            interiorAnchor = FindChildRecursive(vehicleRoot, "Camera_Interior");
            initialized = false;
            if (currentMode == ViewMode.Interior && !CanUseInterior)
                currentMode = ViewMode.Exterior;
        }

        private static Transform FindChildRecursive(Transform root, string childName)
        {
            if (root.name == childName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindChildRecursive(root.GetChild(i), childName);
                if (found != null) return found;
            }
            return null;
        }

        private void Awake()
        {
            currentMode = defaultMode;
            if (persistMode)
            {
                UGCSGameSettings settings = UGCSSettingsService.Load();
                if (settings.cameraMode == "first_person" && CanUseInterior)
                    currentMode = ViewMode.Interior;
                else if (settings.cameraMode == "third_person" && CanUseExterior)
                    currentMode = ViewMode.Exterior;
            }

            Transform initial = ActiveAnchor();
            if (initial != null)
            {
                transform.SetPositionAndRotation(initial.position, initial.rotation);
                initialized = true;
            }
        }

        private void LateUpdate()
        {
            Transform anchor = ActiveAnchor();
            if (anchor == null)
                return;

            if (!initialized)
            {
                transform.SetPositionAndRotation(anchor.position, anchor.rotation);
                initialized = true;
                return;
            }

            float positionBlend = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
            float rotationBlend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, anchor.position, positionBlend);
            transform.rotation = Quaternion.Slerp(transform.rotation, anchor.rotation, rotationBlend);
        }

        /// <summary>UI Button OnClick target. Missing anchors are safely ignored.</summary>
        public void ToggleCameraMode()
        {
            if (currentMode == ViewMode.Exterior)
                SetInteriorView();
            else
                SetExteriorView();
        }

        public void SetExteriorView()
        {
            if (!CanUseExterior) return;
            currentMode = ViewMode.Exterior;
            SaveMode();
        }

        public void SetInteriorView()
        {
            if (!CanUseInterior) return;
            currentMode = ViewMode.Interior;
            SaveMode();
        }

        private Transform ActiveAnchor()
        {
            return currentMode == ViewMode.Interior ? interiorAnchor : exteriorAnchor;
        }

        private void SaveMode()
        {
            if (!persistMode) return;
            UGCSGameSettings settings = UGCSSettingsService.Load();
            settings.cameraMode = currentMode == ViewMode.Interior ? "first_person" : "third_person";
            UGCSSettingsService.Save(settings);
        }
    }
}

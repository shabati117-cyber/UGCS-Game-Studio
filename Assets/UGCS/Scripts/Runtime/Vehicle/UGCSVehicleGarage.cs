using UnityEngine;
using UnityEngine.Events;

namespace UGCS.Vehicle
{
    /// <summary>
    /// Runtime garage presenter: spawns a rotatable preview, applies customization,
    /// and commits a selected vehicle through the existing vehicle selection service.
    /// UI Buttons/Sliders can call the public methods directly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVehicleGarage : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UGCSVehiclesCatalog catalog;
        [SerializeField] private UGCSVehiclesSelection vehicleSelection;
        [SerializeField] private Transform previewRoot;
        [SerializeField] private Transform previewSpawn;
        [SerializeField] private Transform driveSpawnPoint;

        [Header("Preview")]
        [SerializeField, Min(1f)] private float rotationDegreesPerDragUnit = 0.6f;
        [SerializeField, Min(0f)] private float previewRotationSpeed = 120f;

        [Header("Events")]
        [SerializeField] private UnityEvent<string> onVehiclePreviewChanged = new UnityEvent<string>();
        [SerializeField] private UnityEvent<string> onVehicleSelectionFailed = new UnityEvent<string>();
        [SerializeField] private UnityEvent onVehicleEnteredDrive = new UnityEvent();

        private GameObject previewInstance;
        private UGCSVehicleAppearance previewAppearance;
        private string selectedVehicleId;
        private float pendingRotation;

        public string SelectedVehicleId => selectedVehicleId;
        public bool HasPreview => previewInstance != null;

        public void PreviewVehicle(string vehicleId)
        {
            if (catalog == null || !catalog.TryGet(vehicleId, out UGCSVehiclesDefinition definition) ||
                definition.VehiclePrefab == null)
            {
                onVehicleSelectionFailed.Invoke(vehicleId);
                return;
            }

            ClearPreview();
            Transform anchor = previewSpawn != null ? previewSpawn : previewRoot;
            Vector3 position = anchor != null ? anchor.position : transform.position;
            Quaternion rotation = anchor != null ? anchor.rotation : transform.rotation;
            Transform parent = previewRoot != null ? previewRoot : transform;

            previewInstance = Instantiate(definition.VehiclePrefab, position, rotation, parent);
            previewInstance.name = "GaragePreview_" + definition.VehicleId;
            PreparePreviewPhysics(previewInstance);
            previewAppearance = previewInstance.GetComponentInChildren<UGCSVehicleAppearance>(true);
            selectedVehicleId = definition.VehicleId;
            pendingRotation = 0f;
            onVehiclePreviewChanged.Invoke(definition.VehicleId);
        }

        private static void PreparePreviewPhysics(GameObject instance)
        {
            foreach (UGCSArcadeVehicleController controller in instance.GetComponentsInChildren<UGCSArcadeVehicleController>(true))
                controller.enabled = false;

            foreach (Rigidbody body in instance.GetComponentsInChildren<Rigidbody>(true))
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.isKinematic = true;
            }

            foreach (Collider collider in instance.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;
        }

        /// <summary>Call from a drag handler with the horizontal pointer delta.</summary>
        public void RotatePreview(float horizontalDelta)
        {
            if (previewInstance == null) return;
            pendingRotation += horizontalDelta * rotationDegreesPerDragUnit;
        }

        private void Update()
        {
            if (previewInstance == null || Mathf.Abs(pendingRotation) < 0.01f) return;
            float step = Mathf.Clamp(pendingRotation, -previewRotationSpeed * Time.deltaTime,
                previewRotationSpeed * Time.deltaTime);
            previewInstance.transform.Rotate(Vector3.up, step, Space.World);
            pendingRotation -= step;
        }

        public void SetBodyColor(Color color)
        {
            if (previewAppearance != null) previewAppearance.SetBodyColor(color);
        }

        public void SetRoofColor(Color color)
        {
            if (previewAppearance != null) previewAppearance.SetRoofColor(color);
        }

        public void UseBodyColorForRoof()
        {
            if (previewAppearance != null) previewAppearance.UseBodyColorForRoof();
        }

        public void SetSideStripe(Color color, bool visible)
        {
            if (previewAppearance != null) previewAppearance.SetStripe(color, visible);
        }

        public bool EnterDrive()
        {
            if (string.IsNullOrWhiteSpace(selectedVehicleId) || vehicleSelection == null)
            {
                onVehicleSelectionFailed.Invoke(selectedVehicleId);
                return false;
            }

            if (driveSpawnPoint != null)
                vehicleSelection.SetSpawnPoint(driveSpawnPoint);

            bool selected = vehicleSelection.TrySelect(selectedVehicleId);
            if (!selected)
            {
                onVehicleSelectionFailed.Invoke(selectedVehicleId);
                return false;
            }

            ClearPreview();
            onVehicleEnteredDrive.Invoke();
            return true;
        }

        public void ClearPreview()
        {
            if (previewInstance == null) return;
            if (Application.isPlaying) Destroy(previewInstance);
            else DestroyImmediate(previewInstance);
            previewInstance = null;
            previewAppearance = null;
        }

        private void OnDestroy()
        {
            ClearPreview();
        }
    }
}

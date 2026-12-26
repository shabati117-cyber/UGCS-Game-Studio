using UGCS.Input;
using UGCS.Vehicle;
using UnityEngine;
using UnityEngine.UI;

namespace UGCS.UI
{
    /// <summary>
    /// Rebinds mobile HUD controls, speed readout, and camera anchors when a vehicle is spawned/replaced.
    /// Place this component on a persistent HUD object.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSMobileDriveHudBinder : MonoBehaviour
    {
        [SerializeField] private UGCSVehiclesSelection vehicleSelection;
        [SerializeField] private UGCSMobileDriveButton[] driveButtons;
        [SerializeField] private UGCSVehicleCameraRig cameraRig;
        [SerializeField] private Text speedLabel;
        [SerializeField, Min(0.02f)] private float speedRefreshInterval = 0.08f;
        [SerializeField] private string speedSuffix = " km/h";

        private Transform boundVehicle;
        private Rigidbody boundBody;
        private float nextSpeedRefresh;

        private void Update()
        {
            Transform active = vehicleSelection != null ? vehicleSelection.ActiveVehicle : null;
            if (active != boundVehicle)
                BindVehicle(active);

            if (speedLabel == null || boundBody == null || Time.unscaledTime < nextSpeedRefresh)
                return;

            nextSpeedRefresh = Time.unscaledTime + speedRefreshInterval;
            speedLabel.text = Mathf.RoundToInt(boundBody.velocity.magnitude * 3.6f) + speedSuffix;
        }

        public void RefreshBinding()
        {
            BindVehicle(vehicleSelection != null ? vehicleSelection.ActiveVehicle : null);
        }

        private void BindVehicle(Transform vehicle)
        {
            boundVehicle = vehicle;
            boundBody = vehicle != null
                ? vehicle.GetComponent<Rigidbody>() ?? vehicle.GetComponentInChildren<Rigidbody>(true)
                : null;

            UGCSMobileDriveInput input = vehicle != null
                ? vehicle.GetComponent<UGCSMobileDriveInput>() ?? vehicle.GetComponentInChildren<UGCSMobileDriveInput>(true)
                : null;

            if (driveButtons != null)
            {
                foreach (UGCSMobileDriveButton button in driveButtons)
                    if (button != null) button.BindInput(input);
            }

            if (cameraRig != null)
                cameraRig.BindVehicleAnchors(vehicle);

            if (speedLabel != null && boundBody == null)
                speedLabel.text = "0" + speedSuffix;
        }

        private void OnDisable()
        {
            if (driveButtons == null) return;
            foreach (UGCSMobileDriveButton button in driveButtons)
                if (button != null) button.BindInput(null);
        }
    }
}

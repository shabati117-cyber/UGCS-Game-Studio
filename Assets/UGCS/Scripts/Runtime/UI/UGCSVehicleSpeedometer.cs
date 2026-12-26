using UnityEngine;
using UnityEngine.UI;

namespace UGCS.UI
{
    /// <summary>Displays the Rigidbody vehicle speed in km/h on a Unity UI Text element.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class UGCSVehicleSpeedometer : MonoBehaviour
    {
        [SerializeField] private Text speedLabel;
        [SerializeField, Min(1f)] private float refreshInterval = 0.08f;
        [SerializeField] private string suffix = " km/h";
        [SerializeField] private bool showIntegerSpeed = true;

        private Rigidbody body;
        private float nextRefreshTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (speedLabel == null)
                Debug.LogWarning("UGCSVehicleSpeedometer: Assign a UI Text label.", this);
        }

        private void Update()
        {
            if (speedLabel == null || body == null || Time.unscaledTime < nextRefreshTime)
                return;

            nextRefreshTime = Time.unscaledTime + refreshInterval;
            float speed = body.velocity.magnitude * 3.6f;
            string value = showIntegerSpeed
                ? Mathf.RoundToInt(speed).ToString()
                : speed.ToString("0.0");
            speedLabel.text = value + suffix;
        }
    }
}

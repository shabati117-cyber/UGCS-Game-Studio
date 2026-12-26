using UnityEngine;

namespace UGCS.Input
{
    /// <summary>
    /// UI-friendly input adapter. Connect mobile UI pointer callbacks to these public methods.
    /// It deliberately has no dependency on a specific UI package.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSMobileDriveInput : MonoBehaviour
    {
        [Range(-1f, 1f)] [SerializeField] private float steering;
        [Range(0f, 1f)] [SerializeField] private float throttle;
        [Range(0f, 1f)] [SerializeField] private float brake;
        [SerializeField] private bool handbrake;

        public UGCSDriveInputFrame Read()
        {
            return new UGCSDriveInputFrame(steering, throttle, brake, handbrake);
        }

        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => brake = Mathf.Clamp01(value);
        public void SetHandbrake(bool pressed) => handbrake = pressed;

        public void PressThrottle() => SetThrottle(1f);
        public void ReleaseThrottle() => SetThrottle(0f);
        public void PressBrake() => SetBrake(1f);
        public void ReleaseBrake() => SetBrake(0f);
        public void PressHandbrake() => SetHandbrake(true);
        public void ReleaseHandbrake() => SetHandbrake(false);

        public void ResetInput()
        {
            steering = 0f;
            throttle = 0f;
            brake = 0f;
            handbrake = false;
        }

        private void OnDisable() => ResetInput();
    }
}

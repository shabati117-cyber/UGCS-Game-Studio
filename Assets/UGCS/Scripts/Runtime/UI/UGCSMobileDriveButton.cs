using UGCS.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGCS.UI
{
    /// <summary>
    /// Attach to a mobile HUD button and select its action in the Inspector.
    /// Pointer down holds the control; pointer up/exit releases it.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UGCSMobileDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum DriveButtonAction
        {
            SteerLeft,
            SteerRight,
            Throttle,
            Brake,
            Handbrake
        }

        [SerializeField] private UGCSMobileDriveInput driveInput;
        [SerializeField] private DriveButtonAction action;

        public void BindInput(UGCSMobileDriveInput value)
        {
            ReleaseAction();
            driveInput = value;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (driveInput == null) return;

            switch (action)
            {
                case DriveButtonAction.SteerLeft: driveInput.SetSteering(-1f); break;
                case DriveButtonAction.SteerRight: driveInput.SetSteering(1f); break;
                case DriveButtonAction.Throttle: driveInput.PressThrottle(); break;
                case DriveButtonAction.Brake: driveInput.PressBrake(); break;
                case DriveButtonAction.Handbrake: driveInput.PressHandbrake(); break;
            }
        }

        public void OnPointerUp(PointerEventData eventData) => ReleaseAction();
        public void OnPointerExit(PointerEventData eventData) => ReleaseAction();

        private void OnDisable() => ReleaseAction();

        private void ReleaseAction()
        {
            if (driveInput == null) return;

            switch (action)
            {
                case DriveButtonAction.SteerLeft:
                case DriveButtonAction.SteerRight:
                    driveInput.SetSteering(0f);
                    break;
                case DriveButtonAction.Throttle: driveInput.ReleaseThrottle(); break;
                case DriveButtonAction.Brake: driveInput.ReleaseBrake(); break;
                case DriveButtonAction.Handbrake: driveInput.ReleaseHandbrake(); break;
            }
        }
    }
}

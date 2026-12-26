using UGCS.Input;
using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>
    /// Starter arcade controller for a Rigidbody-based vehicle.
    /// This is a prototype controller, not a WheelCollider or simulation-grade vehicle model.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public sealed class UGCSArcadeVehicleController : MonoBehaviour
    {
        [SerializeField] private UGCSMobileDriveInput input;
        [SerializeField, Min(0f)] private float acceleration = 9000f;
        [SerializeField, Min(0f)] private float reverseAcceleration = 4500f;
        [SerializeField, Min(0f)] private float brakingForce = 12000f;
        [SerializeField, Min(0f)] private float maximumSpeedKph = 120f;
        [SerializeField, Min(0f)] private float steeringDegreesPerSecond = 95f;
        [SerializeField, Min(0f)] private float handbrakeDrag = 2.5f;
        [SerializeField] private bool allowReverse = true;

        private Rigidbody body;
        private float normalDrag;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            normalDrag = body.drag;
            if (input == null)
                input = GetComponent<UGCSMobileDriveInput>();
        }

        private void FixedUpdate()
        {
            if (input == null || body == null)
                return;

            UGCSDriveInputFrame frame = input.Read();
            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float speedKph = body.velocity.magnitude * 3.6f;

            if (frame.Throttle > 0f && speedKph < maximumSpeedKph)
            {
                float direction = localVelocity.z < -0.5f ? (allowReverse ? -1f : 0f) : 1f;
                if (direction != 0f)
                    body.AddForce(transform.forward * (frame.Throttle * acceleration * direction), ForceMode.Force);
            }

            if (frame.Brake > 0f)
                body.AddForce(-body.velocity.normalized * (frame.Brake * brakingForce), ForceMode.Force);

            float steeringScale = Mathf.Clamp01(Mathf.Abs(localVelocity.z) / 2f);
            float directionSign = localVelocity.z < -0.1f ? -1f : 1f;
            if (body.velocity.sqrMagnitude > 0.25f)
            {
                float turn = frame.Steering * steeringDegreesPerSecond * steeringScale * directionSign * Time.fixedDeltaTime;
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));
            }

            body.drag = frame.Handbrake ? handbrakeDrag : normalDrag;
        }

        private void OnDisable()
        {
            if (body != null)
                body.drag = normalDrag;
        }
    }
}

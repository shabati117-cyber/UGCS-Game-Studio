using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>Simple third-person follow camera. Assign a vehicle transform as target.</summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVehicleCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 3.2f, -6.5f);
        [SerializeField, Min(0f)] private float positionSharpness = 8f;
        [SerializeField, Min(0f)] private float rotationSharpness = 10f;
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 0f);

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desiredPosition = target.TransformPoint(localOffset);
            float positionBlend = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionBlend);

            Vector3 lookDirection = target.position + lookAtOffset - transform.position;
            if (lookDirection.sqrMagnitude < 0.0001f)
                return;

            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            float rotationBlend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationBlend);
        }
    }
}

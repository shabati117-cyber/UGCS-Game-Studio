using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>Reusable vehicle catalogue entry. Physics tuning is added by the vehicle capability.</summary>
    [CreateAssetMenu(fileName = "VehicleDefinition", menuName = "UGCS/Vehicle Definition")]
    public sealed class UGCSVehiclesDefinition : ScriptableObject
    {
        [SerializeField] private string vehicleId = "vehicle.default";
        [SerializeField] private string displayName = "New Vehicle";
        [SerializeField] private GameObject vehiclePrefab;
        [SerializeField] private bool supportsSeparateRoofColor;
        [SerializeField] private bool supportsSideStripe;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public GameObject VehiclePrefab => vehiclePrefab;
        public bool SupportsSeparateRoofColor => supportsSeparateRoofColor;
        public bool SupportsSideStripe => supportsSideStripe;
    }
}

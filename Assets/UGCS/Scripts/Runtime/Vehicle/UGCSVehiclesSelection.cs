using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>Runtime vehicle spawn/replace service. The caller owns the spawn point and input wiring.</summary>
    [DisallowMultipleComponent]
    public sealed class UGCSVehiclesSelection : MonoBehaviour
    {
        [SerializeField] private UGCSVehiclesCatalog catalog;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform activeVehicle;

        public Transform ActiveVehicle => activeVehicle;

        public void SetSpawnPoint(Transform value)
        {
            if (value != null) spawnPoint = value;
        }

        public bool TrySelect(string vehicleId)
        {
            if (catalog == null || !catalog.TryGet(vehicleId, out var definition) ||
                definition.VehiclePrefab == null) return false;

            var point = spawnPoint != null ? spawnPoint : transform;
            var instance = Instantiate(definition.VehiclePrefab, point.position, point.rotation);
            if (instance == null) return false;

            var previous = activeVehicle;
            activeVehicle = instance.transform;
            if (previous != null) Destroy(previous.gameObject);
            return true;
        }

        public void Despawn()
        {
            if (activeVehicle == null) return;
            Destroy(activeVehicle.gameObject);
            activeVehicle = null;
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace UGCS.Vehicle
{
    /// <summary>Ordered catalogue of vehicle definitions available to a game.</summary>
    [CreateAssetMenu(fileName = "VehiclesCatalog", menuName = "UGCS/Vehicles Catalog")]
    public sealed class UGCSVehiclesCatalog : ScriptableObject
    {
        [SerializeField] private List<UGCSVehiclesDefinition> vehicles = new List<UGCSVehiclesDefinition>();
        public IReadOnlyList<UGCSVehiclesDefinition> Vehicles => vehicles;

        public bool TryGet(string vehicleId, out UGCSVehiclesDefinition definition)
        {
            definition = null;
            if (string.IsNullOrWhiteSpace(vehicleId)) return false;
            foreach (var item in vehicles)
            {
                if (item != null && item.VehicleId == vehicleId)
                {
                    definition = item;
                    return true;
                }
            }
            return false;
        }

        public bool HasDuplicateIds()
        {
            var ids = new HashSet<string>();
            foreach (var item in vehicles)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.VehicleId) || !ids.Add(item.VehicleId))
                    return true;
            }
            return false;
        }
    }
}
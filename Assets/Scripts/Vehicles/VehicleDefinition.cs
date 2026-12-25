using UnityEngine;

namespace CorruptState.Vehicles
{
    [CreateAssetMenu(menuName = "CORRUPT STATE/Vehicle", fileName = "Vehicle_")]
    public sealed class VehicleDefinition : ScriptableObject
    {
        [SerializeField] private string vehicleId;
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int purchasePrice;
        [SerializeField, Min(1f)] private float topSpeedKph = 120f;
        [SerializeField, Min(0f)] private float acceleration = 1200f;
        [SerializeField, Min(0f)] private float braking = 2500f;
        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public int PurchasePrice => purchasePrice;
        public float TopSpeedKph => topSpeedKph;
        public float Acceleration => acceleration;
        public float Braking => braking;
    }
}
using UnityEngine;

namespace CorruptState.Properties
{
    public enum PropertyUse
    {
        Apartment,
        House,
        Business
    }

    [CreateAssetMenu(menuName = "CORRUPT STATE/Property", fileName = "Property_")]
    public sealed class PropertyDefinition : ScriptableObject
    {
        [SerializeField] private string propertyId;
        [SerializeField] private string displayName;
        [SerializeField] private PropertyUse use;
        [SerializeField, Min(0)] private long purchasePrice;
        [SerializeField, Min(0)] private long weeklyRent;
        public string PropertyId => propertyId;
        public string DisplayName => displayName;
        public PropertyUse Use => use;
        public long PurchasePrice => purchasePrice;
        public long WeeklyRent => weeklyRent;
    }
}
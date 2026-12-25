using UnityEngine;

namespace CorruptState.Properties
{
    public sealed class PropertyOwnership : MonoBehaviour
    {
        [SerializeField] private PropertyDefinition definition;
        [SerializeField] private string ownerCitizenId;
        [SerializeField] private bool rented;
        [SerializeField] private long rentPaidUntilUtc;

        public PropertyDefinition Definition => definition;
        public string OwnerCitizenId => ownerCitizenId;
        public bool IsOwned => !string.IsNullOrWhiteSpace(ownerCitizenId);
        public bool IsRented => rented;

        public bool Purchase(string citizenId)
        {
            if (definition == null || IsOwned || string.IsNullOrWhiteSpace(citizenId)) return false;
            ownerCitizenId = citizenId;
            rented = false;
            return true;
        }

        public bool Rent(string citizenId, long paidUntilUtc)
        {
            if (definition == null || IsOwned || string.IsNullOrWhiteSpace(citizenId) ||
                paidUntilUtc <= System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return false;
            ownerCitizenId = citizenId;
            rented = true;
            rentPaidUntilUtc = paidUntilUtc;
            return true;
        }

        public bool IsRentalActive(long utcNow) => rented && utcNow < rentPaidUntilUtc;
    }
}
using UnityEngine;
using CorruptState.Economy;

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

        public bool Purchase(string citizenId, Wallet wallet)
        {
            if (definition == null || IsOwned || string.IsNullOrWhiteSpace(citizenId) ||
                wallet == null || definition.PurchasePrice <= 0 ||
                !wallet.TrySpend(definition.PurchasePrice)) return false;
            ownerCitizenId = citizenId;
            rented = false;
            rentPaidUntilUtc = 0;
            return true;
        }

        public bool Rent(string citizenId, long paidUntilUtc, Wallet wallet)
        {
            if (definition == null || IsOwned || string.IsNullOrWhiteSpace(citizenId) ||
                wallet == null || definition.WeeklyRent <= 0 ||
                paidUntilUtc <= System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() ||
                !wallet.TrySpend(definition.WeeklyRent)) return false;
            ownerCitizenId = citizenId;
            rented = true;
            rentPaidUntilUtc = paidUntilUtc;
            return true;
        }

        public bool IsRentalActive(long utcNow) => rented && utcNow < rentPaidUntilUtc;
    }
}
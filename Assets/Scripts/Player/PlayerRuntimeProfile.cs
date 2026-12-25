using UnityEngine;
using CorruptState.Economy;
using CorruptState.Inventory;
using CorruptState.Save;

namespace CorruptState.Player
{
    [RequireComponent(typeof(Wallet), typeof(PlayerNeeds), typeof(InventorySystem))]
    public sealed class PlayerRuntimeProfile : MonoBehaviour
    {
        [SerializeField] private string firstName = "New";
        [SerializeField] private string lastName = "Citizen";
        [SerializeField] private string citizenId;
        private Wallet wallet;
        private PlayerNeeds needs;

        public string FullName => (firstName + " " + lastName).Trim();
        public string CitizenId => citizenId;

        private void Awake()
        {
            wallet = GetComponent<Wallet>();
            needs = GetComponent<PlayerNeeds>();
            if (string.IsNullOrWhiteSpace(citizenId))
                citizenId = System.Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant();
            RestoreIfPresent();
        }

        public bool SetIdentity(string first, string last)
        {
            first = (first ?? string.Empty).Trim();
            last = (last ?? string.Empty).Trim();
            if (first.Length < 2 || last.Length < 2 || first.Length > 24 || last.Length > 24)
                return false;
            firstName = first;
            lastName = last;
            return true;
        }

        public bool Save()
        {
            LocalPlayerSave data = new LocalPlayerSave
            {
                firstName = firstName,
                lastName = lastName,
                citizenId = citizenId,
                cash = wallet.Cash,
                hunger = needs.Hunger,
                thirst = needs.Thirst,
                posX = transform.position.x,
                posY = transform.position.y,
                posZ = transform.position.z
            };
            return LocalSaveSystem.Save(data);
        }

        private void RestoreIfPresent()
        {
            LocalPlayerSave data = LocalSaveSystem.Load();
            if (data == null) return;
            firstName = data.firstName;
            lastName = data.lastName;
            citizenId = data.citizenId;
            wallet.Restore(data.cash);
            needs.Restore(data.hunger, data.thirst);
            transform.position = new Vector3(data.posX, Mathf.Max(1.05f, data.posY), data.posZ);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationQuit() => Save();
    }
}
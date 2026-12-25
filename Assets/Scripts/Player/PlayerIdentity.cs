using System;
using UnityEngine;

namespace CorruptState.Player
{
    [Serializable]
    public sealed class PlayerIdentity
    {
        [SerializeField] private string firstName;
        [SerializeField] private string lastName;
        [SerializeField] private string citizenId;

        public string FirstName => firstName;
        public string LastName => lastName;
        public string CitizenId => citizenId;
        public string FullName => (firstName + " " + lastName).Trim();

        public bool TrySet(string first, string last)
        {
            first = (first ?? string.Empty).Trim();
            last = (last ?? string.Empty).Trim();
            if (first.Length < 2 || last.Length < 2 || first.Length > 24 || last.Length > 24)
                return false;
            firstName = first;
            lastName = last;
            if (string.IsNullOrWhiteSpace(citizenId))
                citizenId = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant();
            return true;
        }
    }
}
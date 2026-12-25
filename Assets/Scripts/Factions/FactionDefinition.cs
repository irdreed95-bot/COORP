using UnityEngine;

namespace CorruptState.Factions
{
    [CreateAssetMenu(menuName = "CORRUPT STATE/Faction", fileName = "Faction_")]
    public sealed class FactionDefinition : ScriptableObject
    {
        [SerializeField] private string factionId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private string[] rankNames;

        public string FactionId => factionId;
        public string DisplayName => displayName;
        public string Description => description;
        public string[] RankNames => rankNames;
    }
}
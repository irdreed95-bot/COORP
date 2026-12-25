using UnityEngine;

namespace CorruptState.Factions
{
    public sealed class FactionMembership : MonoBehaviour
    {
        [SerializeField] private FactionDefinition faction;
        [SerializeField] private int rankIndex;
        [SerializeField] private int experience;

        public FactionDefinition Faction => faction;
        public int RankIndex => rankIndex;
        public int Experience => experience;
        public string RankName => faction != null && faction.RankNames != null &&
            rankIndex >= 0 && rankIndex < faction.RankNames.Length ? faction.RankNames[rankIndex] : "Unassigned";

        public bool Join(FactionDefinition definition)
        {
            if (definition == null || faction != null) return false;
            faction = definition;
            rankIndex = 0;
            experience = 0;
            return true;
        }

        public void Leave()
        {
            faction = null;
            rankIndex = 0;
            experience = 0;
        }

        public void AddExperience(int amount)
        {
            if (faction == null || amount <= 0) return;
            experience = Mathf.Min(int.MaxValue - amount, experience) + amount;
        }

        public bool SetRank(int newRank)
        {
            if (faction == null || faction.RankNames == null ||
                newRank < 0 || newRank >= faction.RankNames.Length) return false;
            rankIndex = newRank;
            return true;
        }
    }
}
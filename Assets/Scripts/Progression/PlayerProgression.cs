using UnityEngine;

namespace CorruptState.Progression
{
    public sealed class PlayerProgression : MonoBehaviour
    {
        [SerializeField, Min(1)] private int level = 1;
        [SerializeField, Min(0)] private int experience;
        [SerializeField, Min(1)] private int baseExperienceToNextLevel = 100;

        public int Level => level;
        public int Experience => experience;
        public int ExperienceToNextLevel => baseExperienceToNextLevel * level;

        public void AddExperience(int amount)
        {
            if (amount <= 0) return;
            experience = Mathf.Min(int.MaxValue - amount, experience) + amount;
            while (experience >= ExperienceToNextLevel && level < 999)
            {
                experience -= ExperienceToNextLevel;
                level++;
            }
        }
    }
}
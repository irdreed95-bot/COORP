using UnityEngine;
using CorruptState.Core;

namespace CorruptState.Player
{
    public sealed class PlayerNeeds : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;
        [SerializeField] private float hungerDrainPerMinute = 1.2f;
        [SerializeField] private float thirstDrainPerMinute = 1.8f;

        public float Hunger => hunger;
        public float Thirst => thirst;

        private void Update()
        {
            float elapsed = Time.deltaTime / 60f;
            hunger = Mathf.Clamp(hunger - hungerDrainPerMinute * elapsed, 0f, GameConstants.MaxNeedValue);
            thirst = Mathf.Clamp(thirst - thirstDrainPerMinute * elapsed, 0f, GameConstants.MaxNeedValue);
        }

        public void Consume(float food, float water)
        {
            hunger = Mathf.Clamp(hunger + Mathf.Max(0f, food), 0f, 100f);
            thirst = Mathf.Clamp(thirst + Mathf.Max(0f, water), 0f, 100f);
        }

        public void Restore(float savedHunger, float savedThirst)
        {
            hunger = Mathf.Clamp(savedHunger, 0f, 100f);
            thirst = Mathf.Clamp(savedThirst, 0f, 100f);
        }
    }
}
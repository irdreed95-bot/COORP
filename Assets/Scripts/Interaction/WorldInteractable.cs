using UnityEngine;

namespace CorruptState.Interaction
{
    public abstract class WorldInteractable : MonoBehaviour
    {
        [SerializeField] private string prompt = "Interact";
        public string Prompt => prompt;
        public abstract void Interact(GameObject actor);
    }
}
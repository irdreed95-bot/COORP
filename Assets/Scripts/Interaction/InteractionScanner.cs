using UnityEngine;

namespace CorruptState.Interaction
{
    public sealed class InteractionScanner : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private float range = 3f;
        [SerializeField] private LayerMask layers = ~0;

        public WorldInteractable Current { get; private set; }

        private void Update()
        {
            Current = null;
            if (viewCamera == null) return;
            if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward,
                out RaycastHit hit, range, layers))
                Current = hit.collider.GetComponentInParent<WorldInteractable>();
        }

        public bool TryInteract(GameObject actor)
        {
            if (Current == null || actor == null) return false;
            Current.Interact(actor);
            return true;
        }
    }
}
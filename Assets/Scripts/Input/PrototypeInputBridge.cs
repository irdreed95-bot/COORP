using UnityEngine;
using CorruptState.Player;

namespace CorruptState.Input
{
    public sealed class PrototypeInputBridge : MonoBehaviour
    {
        [SerializeField] private ThirdPersonPlayerController player;
        [SerializeField] private FloatingJoystick joystick;

        private void Update()
        {
            if (player == null || (Application.isMobilePlatform && joystick == null)) return;
            Vector2 input = joystick != null ? joystick.Direction :
                new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
            player.SetMoveInput(input);
        }
    }

    public sealed class FloatingJoystick : MonoBehaviour
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 70f;
        public Vector2 Direction { get; private set; }

        public void Begin(Vector2 localPoint) => Move(localPoint);
        public void Move(Vector2 localPoint)
        {
            Direction = Vector2.ClampMagnitude(localPoint / Mathf.Max(1f, radius), 1f);
            if (handle != null) handle.anchoredPosition = Direction * radius;
        }
        public void End()
        {
            Direction = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}

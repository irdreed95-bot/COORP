using UnityEngine;
using CorruptState.Player;
using CorruptState.Economy;
using CorruptState.Interaction;

namespace CorruptState.UI
{
    public sealed class PrototypeMobileHud : MonoBehaviour
    {
        [SerializeField] private ThirdPersonPlayerController player;
        [SerializeField] private PlayerNeeds needs;
        [SerializeField] private Wallet wallet;
        [SerializeField] private PlayerRuntimeProfile profile;
        [SerializeField] private InteractionScanner interactionScanner;
        private Rect moveArea;
        private int activeFinger = -1;
        private Vector2 joystick;

        private void Update()
        {
            moveArea = new Rect(0f, Screen.height * 0.45f, Screen.width * 0.48f, Screen.height * 0.55f);
            bool found = false;
            for (int i = 0; i < UnityEngine.Input.touchCount; i++)
            {
                Touch touch = UnityEngine.Input.GetTouch(i);
                Vector2 guiPoint = new Vector2(touch.position.x, Screen.height - touch.position.y);
                if (touch.phase == TouchPhase.Began && activeFinger == -1 && moveArea.Contains(guiPoint))
                    activeFinger = touch.fingerId;
                if (touch.fingerId != activeFinger) continue;
                found = true;
                Vector2 center = new Vector2(Screen.width * 0.20f, Screen.height * 0.80f);
                Vector2 delta = (guiPoint - center) / 95f;
                joystick = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y), 1f);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    activeFinger = -1;
                    joystick = Vector2.zero;
                }
            }
            if (!found && activeFinger == -1) joystick = Vector2.zero;
            if (player != null) player.SetMoveInput(joystick);
        }

        private void OnGUI()
        {
            GUI.skin.label.fontSize = Mathf.Max(14, Screen.width / 48);
            GUI.skin.button.fontSize = Mathf.Max(14, Screen.width / 52);
            GUI.Label(new Rect(18, 14, Screen.width * 0.6f, 30), "CORRUPT STATE RP");
            string cash = wallet != null ? "$" + wallet.Cash.ToString("N0") : "$0";
            GUI.Label(new Rect(18, 48, 180, 28), cash);
            if (needs != null)
                GUI.Label(new Rect(18, 78, 240, 28), "Food " + Mathf.RoundToInt(needs.Hunger) + "%   Water " + Mathf.RoundToInt(needs.Thirst) + "%");

            float buttonW = Mathf.Clamp(Screen.width * 0.18f, 84f, 150f);
            float buttonH = Mathf.Clamp(Screen.height * 0.09f, 54f, 90f);
            Rect moveBase = new Rect(Screen.width * 0.20f - 54f, Screen.height * 0.80f - 54f, 108f, 108f);
            GUI.Box(moveBase, "MOVE");
            Rect moveKnob = new Rect(moveBase.center.x - 19f + joystick.x * 34f,
                moveBase.center.y - 19f - joystick.y * 34f, 38f, 38f);
            GUI.Box(moveKnob, "");

            Rect interact = new Rect(Screen.width - buttonW - 22f, Screen.height - buttonH - 28f, buttonW, buttonH);
            if (GUI.Button(interact, "INTERACT") && interactionScanner != null)
                interactionScanner.TryInteract(player != null ? player.gameObject : null);
            Rect jump = new Rect(Screen.width - (buttonW * 2f) - 34f, Screen.height - buttonH - 28f, buttonW, buttonH);
            if (GUI.Button(jump, "JUMP") && player != null) player.Jump();

            Rect sprint = new Rect(Screen.width - buttonW - 22f, Screen.height - (buttonH * 2f) - 42f, buttonW, buttonH * 0.72f);
            if (player != null) player.SetSprint(GUI.RepeatButton(sprint, "SPRINT"));

            Rect save = new Rect(Screen.width - buttonW - 22f, Screen.height - (buttonH * 3f) - 52f, buttonW, buttonH * 0.62f);
            if (GUI.Button(save, "SAVE") && profile != null)
                profile.Save();
        }
    }
}
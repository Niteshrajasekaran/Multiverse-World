using UnityEngine;

namespace MultiverseWorld
{
    /// <summary>Simple on-screen controls for touch devices. Desktop and browser builds keep keyboard/mouse.</summary>
    public sealed class MultiverseMobileControls : MonoBehaviour
    {
        public static float MoveX;
        public static float MoveY;
        public static bool LightPressed;
        public static bool HeavyPressed;
        public static bool BlockHeld;
        public static bool DodgePressed;
        public static bool JumpPressed;
        public static bool BlastPressed;
        private GUIStyle buttonStyle;
        private int lookFinger = -1;
        private Vector2 lastLook;

        public static bool Active => Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld;

        private void Update()
        {
            if (!Active) return;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch t = Input.GetTouch(i);
                    if (t.position.x > Screen.width * 0.42f)
                    {
                        if (t.phase == TouchPhase.Began) { lookFinger = t.fingerId; lastLook = t.position; }
                        else if (t.fingerId == lookFinger && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
                        {
                            Vector2 delta = t.position - lastLook;
                            var cam = FindFirstObjectByType<MultiverseCamera>();
                            if (cam) cam.AddTouchLook(delta.x * 0.12f, delta.y * 0.12f);
                            lastLook = t.position;
                        }
                        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) lookFinger = -1;
                    }
                }
            }
        }

        private void LateUpdate()
        {
            LightPressed = HeavyPressed = DodgePressed = JumpPressed = BlastPressed = false;
        }

        private void OnGUI()
        {
            if (!Active) return;
            if (Event.current.type == EventType.Layout) { MoveX = MoveY = 0f; BlockHeld = false; }
            if (buttonStyle == null)
            {
                buttonStyle = new GUIStyle(GUI.skin.button);
                buttonStyle.fontSize = Mathf.Clamp(Screen.height / 34, 18, 32);
                buttonStyle.fontStyle = FontStyle.Bold;
            }
            float unit = Mathf.Clamp(Screen.height * 0.105f, 58f, 100f);
            float left = 22f, bottom = Screen.height - unit * 2.2f;
            Rect up = new Rect(left + unit, bottom, unit, unit);
            Rect down = new Rect(left + unit, bottom + unit, unit, unit);
            Rect leftRect = new Rect(left, bottom + unit, unit, unit);
            Rect rightRect = new Rect(left + unit * 2f, bottom + unit, unit, unit);
            if (GUI.RepeatButton(up, "▲", buttonStyle)) MoveY = 1f;
            if (GUI.RepeatButton(down, "▼", buttonStyle)) MoveY = -1f;
            if (GUI.RepeatButton(leftRect, "◀", buttonStyle)) MoveX = -1f;
            if (GUI.RepeatButton(rightRect, "▶", buttonStyle)) MoveX = 1f;

            float right = Screen.width - unit - 18f;
            float y = Screen.height - unit - 22f;
            if (GUI.Button(new Rect(right, y, unit, unit), "PUNCH", buttonStyle)) LightPressed = true;
            if (GUI.Button(new Rect(right - unit * 1.12f, y - unit * 0.95f, unit, unit), "HEAVY", buttonStyle)) HeavyPressed = true;
            if (GUI.Button(new Rect(right - unit * 1.12f, y + unit * 0.05f, unit, unit), "DODGE", buttonStyle)) DodgePressed = true;
            if (GUI.RepeatButton(new Rect(right, y - unit * 0.95f, unit, unit), "BLOCK", buttonStyle)) BlockHeld = true;
            if (GUI.Button(new Rect(right - unit * 2.25f, y, unit, unit), "BLAST", buttonStyle)) BlastPressed = true;
            if (GUI.Button(new Rect(right - unit * 2.25f, y - unit * 0.95f, unit, unit), "JUMP", buttonStyle)) JumpPressed = true;
        }
    }
}
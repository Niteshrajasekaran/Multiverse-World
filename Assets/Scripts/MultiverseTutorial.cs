using UnityEngine;

namespace MultiverseWorld
{
    /// <summary>Animated, skippable in-game onboarding. Press T to replay after closing.</summary>
    public sealed class MultiverseTutorial : MonoBehaviour
    {
        private static readonly string[] Titles = {
            "WELCOME TO THE MULTIVERSE",
            "MOVE AND EXPLORE",
            "LOOK AROUND",
            "MASTER YOUR POWERS",
            "HAND-TO-HAND COMBAT",
            "DEFEND AND DODGE",
            "YOU ARE READY"
        };
        private static readonly string[] Details = {
            "Your journey begins at the First Shard. Learn the basics before facing the rift creatures.",
            "PC: use W A S D. Touch: use the directional pad on the left side of the screen.",
            "PC: move the mouse while it is locked. Touch: drag on the right half of the screen.",
            "PC: left-click to blast and press Tab to change element. Touch: use BLAST.",
            "PC: press R for a three-hit combo or F for a heavy strike. Touch: use PUNCH or HEAVY.",
            "PC: hold right mouse to block and press Q to dodge. Touch: hold BLOCK or tap DODGE.",
            "Defeat enemies to earn XP and credits. Watch your health and stamina. Good luck, Wanderer!"
        };
        private int step;
        private bool visible = true;
        private float age;
        private GUIStyle heading;
        private GUIStyle body;
        private GUIStyle action;

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            if (Input.GetKeyDown(KeyCode.T)) { visible = true; step = 0; age = 0f; }
            if (Input.GetKeyDown(KeyCode.Escape) && visible) visible = false;
        }

        private void OnGUI()
        {
            if (!visible) return;
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 27, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = Color.white } };
                body = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = Color.white } };
                action = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
            }
            float w = Mathf.Min(620f, Screen.width - 32f), h = 300f;
            float pulse = 1f + Mathf.Sin(age * 3f) * 0.025f;
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f + Mathf.Sin(age * 1.8f) * 5f;
            GUI.Box(new Rect(x, y, w, h), GUIContent.none);
            GUI.Label(new Rect(x + 24, y + 20, w - 48, 54), Titles[step], heading);
            GUI.Label(new Rect(x + 42, y + 91, w - 84, 96), Details[step], body);
            GUI.Label(new Rect(x + 30, y + 195, w - 60, 26), "LESSON " + (step + 1) + " / " + Titles.Length, body);
            float barW = (w - 80) * (step + 1f) / Titles.Length;
            GUI.Box(new Rect(x + 40, y + 232, w - 80, 10), GUIContent.none);
            GUI.Box(new Rect(x + 40, y + 232, barW * pulse, 10), GUIContent.none);
            if (GUI.Button(new Rect(x + w - 150, y + 254, 120, 34), step == Titles.Length - 1 ? "START" : "NEXT", action))
            {
                if (step < Titles.Length - 1) { step++; age = 0f; }
                else visible = false;
            }
            if (GUI.Button(new Rect(x + 30, y + 254, 100, 34), "SKIP", action)) visible = false;
        }
    }
}
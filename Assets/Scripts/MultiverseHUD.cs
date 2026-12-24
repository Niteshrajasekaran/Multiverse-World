using UnityEngine;

namespace MultiverseWorld
{
    public sealed class MultiverseHUD : MonoBehaviour
    {
        private MultiversePlayer player;
        private GUIStyle title;
        private GUIStyle text;
        private GUIStyle panel;

        private void Start() { player = GetComponent<MultiversePlayer>(); }

        private void OnGUI()
        {
            if (!player) return;
            if (title == null)
            {
                title = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                text = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = Color.white } };
                panel = new GUIStyle(GUI.skin.box);
            }
            GUI.Box(new Rect(18, 18, 310, 142), GUIContent.none, panel);
            GUI.Label(new Rect(32, 26, 280, 32), "MULTIVERSE  //  THE FIRST SHARD", title);
            GUI.Label(new Rect(32, 64, 260, 22), "Health  " + player.health + " / " + player.maxHealth, text);
            GUI.Label(new Rect(32, 86, 260, 22), "Level  " + player.level + "     XP  " + player.xp + "     Credits  " + player.credits, text);
            GUI.Label(new Rect(32, 108, 260, 22), "Power  " + player.CurrentPower, text);
            GUI.Box(new Rect(18, Screen.height - 82, 500, 60), GUIContent.none, panel);
            GUI.Label(new Rect(32, Screen.height - 72, 470, 24), "WASD Move  |  Mouse Look  |  Space Jump  |  Shift Sprint  |  LMB Blast  |  Tab Change Power", text);
            GUI.Label(new Rect(Screen.width - 245, 20, 220, 30), "RIFT CREATURES DETECTED", text);
            if (Cursor.lockState != CursorLockMode.Locked)
                GUI.Label(new Rect(Screen.width / 2 - 110, Screen.height / 2, 260, 30), "Click to resume mouse control", title);
            GUI.Label(new Rect(Screen.width / 2 - 10, Screen.height / 2 - 10, 30, 30), "+", title);
        }
    }
}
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
            GUI.Box(new Rect(18, 18, 330, 176), GUIContent.none, panel);
            GUI.Label(new Rect(32, 26, 280, 32), "MULTIVERSE  //  THE FIRST SHARD", title);
            GUI.Label(new Rect(32, 64, 260, 22), "Health  " + player.health + " / " + player.maxHealth, text);
            GUI.Label(new Rect(32, 86, 260, 22), "Level  " + player.level + "     XP  " + player.xp + "     Credits  " + player.credits, text);
            GUI.Label(new Rect(32, 108, 280, 22), "Power  " + player.CurrentPower, text);
            var melee = player.GetComponent<MultiverseMeleeCombat>();
            if (melee)
            {
                GUI.Label(new Rect(32, 132, 90, 20), "Stamina", text);
                GUI.Box(new Rect(105, 135, 190, 12), GUIContent.none);
                GUI.Box(new Rect(105, 135, 190 * melee.stamina / melee.maxStamina, 12), GUIContent.none);
                GUI.Label(new Rect(32, 151, 280, 20), melee.IsBlocking ? "GUARDING" : "Combat ready", text);
            }
            GUI.Box(new Rect(18, Screen.height - 104, 590, 82), GUIContent.none, panel);
            GUI.Label(new Rect(32, Screen.height - 94, 550, 24), "WASD Move | Space Jump | Shift Sprint | LMB Blast | R Combo | F Heavy | RMB Block | Q Dodge", text);
            GUI.Label(new Rect(Screen.width - 245, 20, 220, 30), "RIFT CREATURES DETECTED", text);
            if (Cursor.lockState != CursorLockMode.Locked)
                GUI.Label(new Rect(Screen.width / 2 - 110, Screen.height / 2, 260, 30), "Click to resume mouse control", title);
            GUI.Label(new Rect(Screen.width / 2 - 10, Screen.height / 2 - 10, 30, 30), "+", title);
        }
    }
}
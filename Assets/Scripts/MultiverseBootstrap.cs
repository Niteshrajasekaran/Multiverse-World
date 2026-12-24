using UnityEngine;

namespace MultiverseWorld
{
    public sealed class MultiverseBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (FindFirstObjectByType<MultiverseBootstrap>() != null) return;
            var root = new GameObject("MULTIVERSE WORLD - Runtime");
            root.AddComponent<MultiverseBootstrap>();
        }

        private void Start()
        {
            if (FindFirstObjectByType<MultiversePlayer>() != null) return;
            
            BuildLighting();
            MultiverseWorldBuilder.Build();
            var player = new GameObject("Player - Wanderer");
            player.transform.position = new Vector3(0f, 2f, 0f);
            player.AddComponent<CharacterController>();
            player.AddComponent<MultiversePlayer>();
            player.AddComponent<MultiverseMeleeCombat>();
            player.AddComponent<MultiverseHUD>();
            player.AddComponent<MultiverseMobileControls>();
            player.AddComponent<MultiverseTutorial>();
            SpawnCamera(player.transform);
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = new Vector3(Mathf.Cos(i * Mathf.PI / 4f) * 18f, 1f, Mathf.Sin(i * Mathf.PI / 4f) * 18f);
                MultiverseWorldBuilder.SpawnEnemy(p, i % 3 == 0 ? "Rift Stalker" : "Voidling");
            }
        }

        private static void BuildLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.23f, 0.3f, 0.48f);
            RenderSettings.ambientEquatorColor = new Color(0.12f, 0.16f, 0.24f);
            RenderSettings.ambientGroundColor = new Color(0.035f, 0.045f, 0.08f);
            var sun = new GameObject("Multiverse Key Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.color = new Color(0.72f, 0.82f, 1f);
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private static void SpawnCamera(Transform target)
        {
            // Reuse the scene camera so the generated world has one clear gameplay view.
            Camera cam = Camera.main;
            if (!cam)
            {
                var cameraObject = new GameObject("Third Person Camera");
                cam = cameraObject.AddComponent<Camera>();
                cam.tag = "MainCamera";
            }

            cam.fieldOfView = 68f;
            if (!cam.GetComponent<AudioListener>())
                cam.gameObject.AddComponent<AudioListener>();

            var rig = cam.GetComponent<MultiverseCamera>();
            if (!rig) rig = cam.gameObject.AddComponent<MultiverseCamera>();
            rig.target = target;
        }
    }
}
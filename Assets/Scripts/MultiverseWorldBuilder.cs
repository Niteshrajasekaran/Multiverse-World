using UnityEngine;

namespace MultiverseWorld
{
    public static class MultiverseWorldBuilder
    {
        public static void Build()
        {
            Material ground = MakeMaterial(new Color(0.075f, 0.12f, 0.16f));
            Material stone = MakeMaterial(new Color(0.18f, 0.23f, 0.31f));
            Material glow = MakeMaterial(new Color(0.12f, 0.65f, 0.95f), true);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "The First Shard - Ground";
            floor.transform.localScale = new Vector3(12f, 1f, 12f);
            floor.GetComponent<Renderer>().material = ground;
            for (int i = 0; i < 18; i++)
            {
                float a = i * Mathf.PI * 2f / 18f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 35f, 0f, Mathf.Sin(a) * 35f);
                var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pillar.name = "Ancient Rift Pillar";
                pillar.transform.position = p + Vector3.up * (2f + (i % 4));
                pillar.transform.localScale = new Vector3(1.4f, 2f + (i % 4), 1.4f);
                pillar.GetComponent<Renderer>().material = stone;
                for (int j = 0; j < 10; j++)
                {
                    float ringAngle = j * Mathf.PI * 2f / 10f;
                    var shard = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    shard.name = "Rift Ring Shard";
                    shard.transform.position = p + Vector3.up * 5.2f + new Vector3(Mathf.Cos(ringAngle), 0f, Mathf.Sin(ringAngle)) * 2.4f;
                    shard.transform.localScale = Vector3.one * 0.42f;
                    shard.GetComponent<Renderer>().material = glow;
                    Object.Destroy(shard.GetComponent<Collider>());
                }
            }
            for (int i = 0; i < 45; i++)
            {
                float a = i * 2.399f;
                float r = 12f + (i % 8) * 5f;
                Vector3 p = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Crystal Tree Trunk";
                trunk.transform.position = p + Vector3.up * 1.5f;
                trunk.transform.localScale = new Vector3(0.35f, 1.5f, 0.35f);
                trunk.GetComponent<Renderer>().material = stone;
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Crystal Canopy";
                crown.transform.position = p + Vector3.up * 3.3f;
                crown.transform.localScale = new Vector3(2.2f, 2.8f, 2.2f);
                crown.GetComponent<Renderer>().material = glow;
            }
            var beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beacon.name = "Central Universe Beacon";
            beacon.transform.position = new Vector3(0f, 3f, 22f);
            beacon.transform.localScale = new Vector3(3f, 3f, 3f);
            beacon.GetComponent<Renderer>().material = glow;
            var beaconLight = beacon.AddComponent<Light>();
            beaconLight.type = LightType.Point;
            beaconLight.range = 22f;
            beaconLight.intensity = 3f;
            beaconLight.color = new Color(0.1f, 0.6f, 1f);
        }

        public static void SpawnEnemy(Vector3 position, string name)
        {
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = name;
            enemy.transform.position = position;
            enemy.transform.localScale = new Vector3(1.15f, 1.2f, 1.15f);

            // Keep the root capsule as the enemy hit collider, but show an assembled creature model.
            var rootRenderer = enemy.GetComponent<Renderer>();
            if (rootRenderer) rootRenderer.enabled = false;
            var visualRoot = new GameObject(name + " - Visual Root");
            visualRoot.transform.SetParent(enemy.transform, false);
            visualRoot.transform.localPosition = Vector3.down / enemy.transform.localScale.y;
            MultiverseVisualFactory.CreateEnemy(visualRoot.transform, name);
            enemy.AddComponent<MultiverseEnemy>().displayName = name;
        }

        private static Material MakeMaterial(Color color, bool emissive = false)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(shader);
            m.color = color;
            if (emissive && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 1.8f);
            }
            return m;
        }
    }
}
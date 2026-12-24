using UnityEngine;

namespace MultiverseWorld
{
    /// <summary>
    /// Builds starter character art from layered meshes and creates a small runtime sprite
    /// for enemy markers. These are procedural visuals; they do not replace authored FBX/PNG assets.
    /// </summary>
    public static class MultiverseVisualFactory
    {
        private static Sprite riftMarker;

        public static void CreatePlayer(Transform parent)
        {
            var model = new GameObject("Wanderer - Astral Guardian Model");
            model.transform.SetParent(parent, false);
            BuildHumanoid(model.transform, false, "Wanderer");
        }

        public static void CreateEnemy(Transform parent, string enemyName)
        {
            var model = new GameObject(enemyName + " - Rift Creature Model");
            model.transform.SetParent(parent, false);
            BuildHumanoid(model.transform, true, enemyName);
        }

        private static void BuildHumanoid(Transform root, bool hostile, string characterName)
        {
            Color bodyColor = hostile ? new Color(0.16f, 0.07f, 0.25f) : new Color(0.055f, 0.22f, 0.31f);
            Color armorColor = hostile ? new Color(0.30f, 0.12f, 0.43f) : new Color(0.12f, 0.42f, 0.53f);
            Color glowColor = hostile ? new Color(1f, 0.12f, 0.72f) : new Color(0.12f, 0.88f, 1f);
            Color darkColor = new Color(0.025f, 0.035f, 0.065f);

            Material body = MakeMaterial(bodyColor, false);
            Material armor = MakeMaterial(armorColor, false);
            Material dark = MakeMaterial(darkColor, false);
            Material glow = MakeMaterial(glowColor, true);

            Transform torso = Part(PrimitiveType.Capsule, "Torso", root, new Vector3(0f, 1.23f, 0f),
                new Vector3(0.66f, 0.63f, 0.38f), body);
            Part(PrimitiveType.Cube, "Chest armor", root, new Vector3(0f, 1.38f, 0.245f),
                new Vector3(0.60f, 0.48f, 0.13f), armor);
            Part(PrimitiveType.Cube, "Utility belt", root, new Vector3(0f, 0.87f, 0.015f),
                new Vector3(0.53f, 0.20f, 0.38f), dark);
            Part(PrimitiveType.Sphere, "Chest energy core", root, new Vector3(0f, 1.43f, 0.326f),
                new Vector3(0.16f, 0.16f, 0.07f), glow);
            Part(PrimitiveType.Cube, "Back reactor", root, new Vector3(0f, 1.35f, -0.27f),
                new Vector3(0.40f, 0.54f, 0.18f), dark);
            Part(PrimitiveType.Sphere, "Reactor light", root, new Vector3(0f, 1.43f, -0.38f),
                new Vector3(0.20f, 0.24f, 0.06f), glow);

            Part(PrimitiveType.Cylinder, "Neck", root, new Vector3(0f, 1.70f, 0f),
                new Vector3(0.17f, 0.14f, 0.17f), dark);
            Transform head = Part(PrimitiveType.Sphere, "Head", root, new Vector3(0f, 1.98f, 0.015f),
                new Vector3(0.36f, 0.40f, 0.34f), body);
            Part(PrimitiveType.Sphere, "Helmet crown", root, new Vector3(0f, 2.13f, -0.015f),
                new Vector3(0.38f, 0.28f, 0.36f), armor);
            Part(PrimitiveType.Cube, "Glowing face visor", root, new Vector3(0f, 1.99f, 0.294f),
                new Vector3(0.29f, 0.075f, 0.045f), glow);

            Transform leftShoulder = Part(PrimitiveType.Sphere, "Left shoulder armor", root,
                new Vector3(-0.51f, 1.49f, 0f), new Vector3(0.34f, 0.26f, 0.34f), armor);
            Transform rightShoulder = Part(PrimitiveType.Sphere, "Right shoulder armor", root,
                new Vector3(0.51f, 1.49f, 0f), new Vector3(0.34f, 0.26f, 0.34f), armor);

            Transform leftArm = MakeLimb(root, "Left arm", -0.49f, 1.40f, body, armor, dark);
            Transform rightArm = MakeLimb(root, "Right arm", 0.49f, 1.40f, body, armor, dark);
            Transform leftLeg = MakeLeg(root, "Left leg", -0.20f, body, armor, dark);
            Transform rightLeg = MakeLeg(root, "Right leg", 0.20f, body, armor, dark);

            if (hostile)
            {
                AddSpike(root, "Left horn", new Vector3(-0.24f, 2.30f, 0.03f), new Vector3(0.11f, 0.38f, 0.11f), -24f, glow);
                AddSpike(root, "Right horn", new Vector3(0.24f, 2.30f, 0.03f), new Vector3(0.11f, 0.38f, 0.11f), 24f, glow);
                AddSpike(root, "Left back spike", new Vector3(-0.62f, 1.82f, -0.12f), new Vector3(0.12f, 0.38f, 0.12f), -42f, armor);
                AddSpike(root, "Right back spike", new Vector3(0.62f, 1.82f, -0.12f), new Vector3(0.12f, 0.38f, 0.12f), 42f, armor);
                if (characterName.IndexOf("Stalker", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    root.localScale = Vector3.one * 1.12f;
            }
            else
            {
                Part(PrimitiveType.Sphere, "Left shoulder rune", root, new Vector3(-0.52f, 1.52f, 0.20f),
                    new Vector3(0.12f, 0.12f, 0.06f), glow);
                Part(PrimitiveType.Sphere, "Right shoulder rune", root, new Vector3(0.52f, 1.52f, 0.20f),
                    new Vector3(0.12f, 0.12f, 0.06f), glow);
            }

            var rig = root.gameObject.AddComponent<MultiverseCharacterRig>();
            rig.Configure(leftArm, rightArm, leftLeg, rightLeg, torso, head, hostile);

            if (hostile) AddRiftMarker(root, glowColor);
        }

        private static Transform MakeLimb(Transform root, string label, float x, float y,
            Material body, Material armor, Material dark)
        {
            var pivot = new GameObject(label + " pivot").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = new Vector3(x, y, 0f);
            Part(PrimitiveType.Capsule, label + " upper", pivot, new Vector3(0f, -0.27f, 0f),
                new Vector3(0.19f, 0.34f, 0.19f), body);
            Part(PrimitiveType.Capsule, label + " gauntlet", pivot, new Vector3(0f, -0.57f, 0.035f),
                new Vector3(0.17f, 0.22f, 0.17f), armor);
            Part(PrimitiveType.Sphere, label + " hand", pivot, new Vector3(0f, -0.77f, 0.06f),
                new Vector3(0.17f, 0.16f, 0.17f), dark);
            return pivot;
        }

        private static Transform MakeLeg(Transform root, string label, float x,
            Material body, Material armor, Material dark)
        {
            var pivot = new GameObject(label + " pivot").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = new Vector3(x, 0.78f, 0f);
            Part(PrimitiveType.Capsule, label + " shin", pivot, new Vector3(0f, -0.28f, 0f),
                new Vector3(0.22f, 0.37f, 0.22f), body);
            Part(PrimitiveType.Cube, label + " knee guard", pivot, new Vector3(0f, -0.12f, 0.17f),
                new Vector3(0.25f, 0.22f, 0.12f), armor);
            Part(PrimitiveType.Cube, label + " boot", pivot, new Vector3(0f, -0.58f, 0.10f),
                new Vector3(0.31f, 0.18f, 0.43f), dark);
            return pivot;
        }

        private static void AddSpike(Transform root, string label, Vector3 position,
            Vector3 scale, float angle, Material material)
        {
            Transform spike = Part(PrimitiveType.Capsule, label, root, position, scale, material);
            spike.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private static Transform Part(PrimitiveType type, string label, Transform parent,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer) renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider) Object.Destroy(collider);
            return part.transform;
        }

        private static Material MakeMaterial(Color color, bool emissive)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ??
                            Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.28f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.62f);
            if (emissive && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 2.2f);
            }
            return material;
        }

        private static void AddRiftMarker(Transform parent, Color color)
        {
            var marker = new GameObject("Floating rift symbol - generated sprite");
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = new Vector3(0f, 2.78f, 0f);
            marker.transform.localScale = Vector3.one * 0.58f;
            SpriteRenderer spriteRenderer = marker.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = GetRiftMarkerSprite();
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = 10;
            marker.AddComponent<MultiverseBillboard>();
        }

        private static Sprite GetRiftMarkerSprite()
        {
            if (riftMarker) return riftMarker;

            const int size = 96;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Generated Rift Sigil Sprite";
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f - size * 0.5f) / (size * 0.5f);
                    float py = (y + 0.5f - size * 0.5f) / (size * 0.5f);
                    float radius = Mathf.Sqrt(px * px + py * py);
                    float diamond = Mathf.Abs(px) + Mathf.Abs(py);
                    float alpha = 0f;
                    if (Mathf.Abs(radius - 0.68f) < 0.075f) alpha = 1f;
                    if (Mathf.Abs(diamond - 0.43f) < 0.055f) alpha = 1f;
                    if (radius < 0.12f) alpha = 1f;
                    if (Mathf.Abs(px) < 0.035f && Mathf.Abs(py) < 0.30f) alpha = 1f;
                    if (Mathf.Abs(py) < 0.035f && Mathf.Abs(px) < 0.30f) alpha = 1f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            riftMarker = Sprite.Create(texture, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), size);
            riftMarker.name = "Rift Sigil - Runtime Sprite";
            return riftMarker;
        }
    }

    /// <summary>Simple procedural walk cycle used until authored skeletal animation is added.</summary>
    public sealed class MultiverseCharacterRig : MonoBehaviour
    {
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform torso;
        private Transform head;
        private bool hostile;
        private Vector3 lastPosition;
        private float phase;
        private float attack;
        private bool blocking;
        private bool initialized;

        public void Configure(Transform lArm, Transform rArm, Transform lLeg, Transform rLeg,
            Transform body, Transform headTransform, bool isHostile)
        {
            leftArm = lArm;
            rightArm = rArm;
            leftLeg = lLeg;
            rightLeg = rLeg;
            torso = body;
            head = headTransform;
            hostile = isHostile;
        }

        public void SetCombatPose(float attackAmount, bool isBlocking)
        {
            attack = Mathf.Clamp01(attackAmount);
            blocking = isBlocking;
        }

        private void LateUpdate()
        {
            Transform root = transform.parent;
            if (!root) return;
            if (!initialized)
            {
                lastPosition = root.position;
                initialized = true;
            }

            float dt = Mathf.Max(Time.deltaTime, 0.001f);
            Vector3 delta = root.position - lastPosition;
            lastPosition = root.position;
            delta.y = 0f;
            float movement = Mathf.Clamp01(delta.magnitude / dt / 2.7f);
            phase += dt * Mathf.Lerp(2.1f, 9f, movement);

            float stride = Mathf.Sin(phase) * 26f * movement;
            leftLeg.localRotation = Quaternion.Euler(stride, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-stride, 0f, 0f);

            float armSwing = Mathf.Sin(phase + Mathf.PI) * 22f * movement;
            if (blocking)
            {
                leftArm.localRotation = Quaternion.Euler(-58f, 0f, -27f);
                rightArm.localRotation = Quaternion.Euler(-58f, 0f, 27f);
            }
            else
            {
                float raised = attack * 82f;
                leftArm.localRotation = Quaternion.Euler(armSwing - raised * 0.35f, 0f, -10f);
                rightArm.localRotation = Quaternion.Euler(-armSwing - raised, 0f, 10f);
                if (hostile)
                {
                    leftArm.localRotation *= Quaternion.Euler(0f, 0f, -7f);
                    rightArm.localRotation *= Quaternion.Euler(0f, 0f, 7f);
                }
            }

            Vector3 torsoPosition = new Vector3(0f, 1.23f + Mathf.Abs(Mathf.Sin(phase)) * 0.025f * movement, 0f);
            torso.localPosition = torsoPosition;
            head.localRotation = Quaternion.Euler(Mathf.Sin(phase * 1.7f) * 2f, 0f, 0f);
        }
    }

    public sealed class MultiverseBillboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam) transform.rotation = cam.transform.rotation;
        }
    }
}

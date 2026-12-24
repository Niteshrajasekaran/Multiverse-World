using UnityEngine;

namespace MultiverseWorld
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class MultiversePlayer : MonoBehaviour
    {
        public float moveSpeed = 7f;
        public float sprintMultiplier = 1.55f;
        public float jumpHeight = 1.5f;
        public float gravity = -24f;
        public int maxHealth = 100;
        public int health = 100;
        public int level = 1;
        public int xp = 0;
        public int credits = 150;
        public int powerIndex = 0;
        public string[] powers = { "Lightning", "Fire", "Water", "Wind", "Earth", "Cosmic" };
        private CharacterController controller;
        private float verticalVelocity;
        private float attackCooldown;
        private float yaw;
        private readonly Color[] powerColors = {
            new Color(0.2f,0.75f,1f), new Color(1f,0.25f,0.06f),
            new Color(0.15f,0.65f,1f), new Color(0.7f,0.9f,1f),
            new Color(0.55f,0.34f,0.16f), new Color(0.75f,0.3f,1f)
        };

        public string CurrentPower => powers[powerIndex % powers.Length];
        public Color CurrentColor => powerColors[powerIndex % powerColors.Length];

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = 1.9f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.95f, 0f);
            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Wanderer - Placeholder Character";
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, 0f, 0f);
            visual.transform.localScale = new Vector3(0.72f, 0.95f, 0.72f);
            Destroy(visual.GetComponent<Collider>());
            var bodyMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            bodyMaterial.color = new Color(0.12f, 0.62f, 0.82f);
            visual.GetComponent<Renderer>().material = bodyMaterial;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
            if (Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
            if (Input.GetKeyDown(KeyCode.Tab)) powerIndex = (powerIndex + 1) % powers.Length;
            Move();
            attackCooldown -= Time.deltaTime;
            if ((Input.GetMouseButton(0) || MultiverseMobileControls.BlastPressed) && attackCooldown <= 0f)
            {
                Fire();
                attackCooldown = 0.42f;
            }
        }

        private void Move()
        {
            var cam = Camera.main;
            Vector3 forward = cam ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = cam ? Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized : transform.right;
            float h = Input.GetAxisRaw("Horizontal") + MultiverseMobileControls.MoveX;
            float v = Input.GetAxisRaw("Vertical") + MultiverseMobileControls.MoveY;
            Vector3 input = Vector3.ClampMagnitude(forward * Mathf.Clamp(v, -1f, 1f) + right * Mathf.Clamp(h, -1f, 1f), 1f);
            if (input.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(input), 14f * Time.deltaTime);
            }
            float speed = moveSpeed * ((Input.GetKey(KeyCode.LeftShift)) ? sprintMultiplier : 1f);
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (controller.isGrounded && (Input.GetKeyDown(KeyCode.Space) || MultiverseMobileControls.JumpPressed)) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((input * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        private void Fire()
        {
            Vector3 origin = transform.position + Vector3.up * 1.35f + transform.forward * 0.6f;
            Vector3 direction = Camera.main ? Camera.main.transform.forward : transform.forward;
            var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name = CurrentPower + " Energy Bolt";
            orb.transform.position = origin;
            orb.transform.localScale = Vector3.one * 0.38f;
            var renderer = orb.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            renderer.material.color = CurrentColor;
            var light = orb.AddComponent<Light>();
            light.color = CurrentColor;
            light.range = 5f;
            light.intensity = 2.4f;
            var projectile = orb.AddComponent<MultiverseProjectile>();
            projectile.direction = direction.normalized;
            projectile.damage = 35 + level * 2;
            projectile.tint = CurrentColor;
            Destroy(orb, 4f);
        }

        public void TakeDamage(int amount)
        {
            var melee = GetComponent<MultiverseMeleeCombat>();
            if (melee) amount = melee.MitigateDamage(amount);
            health = Mathf.Max(0, health - amount);
            if (health == 0)
            {
                health = maxHealth;
                transform.position = new Vector3(0f, 2f, 0f);
                xp = Mathf.Max(0, xp - 15);
            }
        }

        public void AddReward(int amount)
        {
            xp += amount;
            credits += 20;
            while (xp >= level * 100)
            {
                xp -= level * 100;
                level++;
                maxHealth += 10;
                health = maxHealth;
                moveSpeed += 0.15f;
            }
        }
    }

    public sealed class MultiverseProjectile : MonoBehaviour
    {
        public Vector3 direction;
        public int damage = 30;
        public Color tint = Color.cyan;
        private float speed = 24f;

        private void Update()
        {
            transform.position += direction * speed * Time.deltaTime;
            transform.Rotate(180f * Time.deltaTime, 260f * Time.deltaTime, 0f);
            var hit = Physics.OverlapSphere(transform.position, 0.38f);
            foreach (var c in hit)
            {
                var enemy = c.GetComponentInParent<MultiverseEnemy>();
                if (enemy)
                {
                    enemy.Hit(damage, tint);
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
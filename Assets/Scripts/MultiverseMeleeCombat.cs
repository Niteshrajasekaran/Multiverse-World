using UnityEngine;

namespace MultiverseWorld
{
    // Animation-ready combat controller with procedural placeholder arm motion.
    // Replace the procedural arm transforms with an Animator rig when character assets are added.
    public sealed class MultiverseMeleeCombat : MonoBehaviour
    {
        [Header("Combat tuning")]
        public int lightDamage = 18;
        public int heavyDamage = 34;
        public float lightRange = 1.65f;
        public float heavyRange = 1.9f;
        public float maxStamina = 100f;
        public float stamina = 100f;
        public float staminaRegen = 24f;
        public float blockDamageMultiplier = 0.22f;
        public bool IsBlocking { get; private set; }

        private MultiversePlayer player;
        private CharacterController controller;
        private Transform leftArm;
        private Transform rightArm;
        private float attackTimer;
        private float attackDuration;
        private float comboWindow;
        private int comboStep;
        private float dodgeTimer;
        private float dodgeCooldown;
        private Vector3 dodgeDirection;
        private Material armMaterial;

        private void Awake()
        {
            player = GetComponent<MultiversePlayer>();
            controller = GetComponent<CharacterController>();
            armMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            armMaterial.color = new Color(0.075f, 0.12f, 0.17f);
            leftArm = CreateArm("Left forearm", -0.39f);
            rightArm = CreateArm("Right forearm", 0.39f);
        }

        private Transform CreateArm(string armName, float x)
        {
            var arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            arm.name = armName + " - procedural combat rig";
            arm.transform.SetParent(transform, false);
            arm.transform.localScale = new Vector3(0.19f, 0.34f, 0.19f);
            arm.transform.localPosition = new Vector3(x, 1.05f, 0.22f);
            arm.GetComponent<Renderer>().material = armMaterial;
            Destroy(arm.GetComponent<Collider>());
            return arm.transform;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            stamina = Mathf.Min(maxStamina, stamina + staminaRegen * dt);
            attackTimer = Mathf.Max(0f, attackTimer - dt);
            comboWindow = Mathf.Max(0f, comboWindow - dt);
            dodgeCooldown = Mathf.Max(0f, dodgeCooldown - dt);
            IsBlocking = (Input.GetMouseButton(1) || MultiverseMobileControls.BlockHeld) && stamina > 1f && dodgeTimer <= 0f;

            if (IsBlocking) stamina = Mathf.Max(0f, stamina - 13f * dt);
            if (Input.GetKeyDown(KeyCode.R) || MultiverseMobileControls.LightPressed) LightAttack();
            if (Input.GetKeyDown(KeyCode.F) || MultiverseMobileControls.HeavyPressed) HeavyAttack();
            if (Input.GetKeyDown(KeyCode.Q) || MultiverseMobileControls.DodgePressed) Dodge();

            if (dodgeTimer > 0f)
            {
                dodgeTimer -= dt;
                if (controller && controller.enabled)
                    controller.Move(dodgeDirection * (10.5f * dt));
            }

            AnimateArms();
        }

        private void LightAttack()
        {
            if (attackTimer > 0.08f || IsBlocking || dodgeTimer > 0f || stamina < 8f) return;
            comboStep = comboWindow > 0f ? (comboStep % 3) + 1 : 1;
            comboWindow = 0.85f;
            attackDuration = 0.32f;
            attackTimer = attackDuration;
            stamina -= 8f;
            ResolveStrike(lightDamage + (comboStep == 3 ? 8 : 0), lightRange, 0.22f);
        }

        private void HeavyAttack()
        {
            if (attackTimer > 0.08f || IsBlocking || dodgeTimer > 0f || stamina < 27f) return;
            comboStep = 0;
            comboWindow = 0f;
            attackDuration = 0.58f;
            attackTimer = attackDuration;
            stamina -= 27f;
            ResolveStrike(heavyDamage, heavyRange, 0.42f);
        }

        private void ResolveStrike(int damage, float range, float radius)
        {
            Vector3 center = transform.position + Vector3.up * 1.05f + transform.forward * (range * 0.68f);
            Collider[] hits = Physics.OverlapSphere(center, radius + range * 0.35f);
            foreach (Collider hit in hits)
            {
                var enemy = hit.GetComponentInParent<MultiverseEnemy>();
                if (!enemy || enemy.health <= 0) continue;
                Vector3 toEnemy = enemy.transform.position - transform.position;
                toEnemy.y = 0f;
                if (toEnemy.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, toEnemy) > 78f) continue;
                enemy.Hit(damage, new Color(1f, 0.72f, 0.38f));
                enemy.transform.position += toEnemy.normalized * (damage >= heavyDamage ? 1.15f : 0.48f);
            }
        }

        private void Dodge()
        {
            if (dodgeCooldown > 0f || stamina < 22f || IsBlocking) return;
            Vector3 input = transform.right * transform.right * (Input.GetAxisRaw("Horizontal") + MultiverseMobileControls.MoveX) + transform.forward * (Input.GetAxisRaw("Vertical") + MultiverseMobileControls.MoveY);
            dodgeDirection = input.sqrMagnitude > 0.1f ? input.normalized : -transform.forward;
            dodgeTimer = 0.22f;
            dodgeCooldown = 0.85f;
            stamina -= 22f;
        }

        private void AnimateArms()
        {
            float t = attackDuration > 0f ? 1f - attackTimer / attackDuration : 1f;
            float swing = attackTimer > 0f ? Mathf.Sin(t * Mathf.PI) : 0f;
            float block = IsBlocking ? 1f : 0f;
            Vector3 leftPos = new Vector3(-0.39f, 1.05f + block * 0.12f, 0.22f + block * 0.28f);
            Vector3 rightPos = new Vector3(0.39f, 1.05f + block * 0.12f, 0.22f + block * 0.28f);
            leftArm.localPosition = Vector3.Lerp(leftArm.localPosition, leftPos, 18f * Time.deltaTime);
            rightArm.localPosition = Vector3.Lerp(rightArm.localPosition, rightPos, 18f * Time.deltaTime);
            leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, Quaternion.Euler(-18f - swing * 48f, 0f, -18f), 18f * Time.deltaTime);
            rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, Quaternion.Euler(-18f - swing * 48f, 0f, 18f), 18f * Time.deltaTime);
            if (IsBlocking)
            {
                leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, Quaternion.Euler(-55f, 0f, -28f), 12f * Time.deltaTime);
                rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, Quaternion.Euler(-55f, 0f, 28f), 12f * Time.deltaTime);
            }
        }

        public int MitigateDamage(int incoming)
        {
            if (!IsBlocking || stamina <= 0f) return incoming;
            stamina = Mathf.Max(0f, stamina - incoming * 0.65f);
            return Mathf.CeilToInt(incoming * blockDamageMultiplier);
        }

        private void OnDestroy()
        {
            if (armMaterial) Destroy(armMaterial);
        }
    }
}

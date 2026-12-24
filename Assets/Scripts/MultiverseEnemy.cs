using UnityEngine;

namespace MultiverseWorld
{
    public sealed class MultiverseEnemy : MonoBehaviour
    {
        public string displayName = "Voidling";
        public int maxHealth = 100;
        public int health = 100;
        public float moveSpeed = 2.2f;
        private Transform target;
        private Renderer body;
        private float attackTimer;

        private void Start()
        {
            target = FindFirstObjectByType<MultiversePlayer>()?.transform;
            body = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            if (!target || health <= 0) return;
            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            if (delta.magnitude > 1.7f)
            {
                transform.position += delta.normalized * moveSpeed * Time.deltaTime;
                if (delta.sqrMagnitude > 0.1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(delta), 5f * Time.deltaTime);
            }
            else
            {
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0f)
                {
                    target.GetComponent<MultiversePlayer>()?.TakeDamage(8);
                    attackTimer = 1.4f;
                }
            }
        }

        public void Hit(int damage, Color hitColor)
        {
            if (health <= 0) return;
            health -= damage;
            if (body) body.material.color = hitColor;
            if (health <= 0)
            {
                var player = FindFirstObjectByType<MultiversePlayer>();
                if (player) player.AddReward(35);
                Destroy(gameObject);
            }
        }
    }
}
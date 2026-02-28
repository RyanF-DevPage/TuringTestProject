using UnityEngine;
using UnityEngine.Events;

namespace TuringTest
{
    public class Enemy: MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private HealthBar healthBar;

        private float currentHealth;

        public UnityEvent<Enemy> OnEliminated;

        private void Start()
        {
            currentHealth = maxHealth;
            healthBar.SetHealth(currentHealth);
        }
        void LateUpdate()
        {
            healthBar.transform.position = transform.position + Vector3.up * 4f;
        }

        public void TakeDamage(float damage)
        {
            currentHealth -= damage;

            if (currentHealth <= 0f)
            {
                Destroy(transform.parent.parent.gameObject);
                OnEliminated?.Invoke(this);
            }

            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

            healthBar.SetHealth(currentHealth / maxHealth);
        }
    }
}

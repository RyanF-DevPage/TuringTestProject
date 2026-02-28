using UnityEngine;
using System;

namespace TuringTest
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth;

        public Action<float> OnHealthUpdate;
        public Action OnDeath;

        public bool isDead { get; private set; }
        private float health;

        void Start()
        {
            health = maxHealth;
            OnHealthUpdate(health);

        }

        public void ChangeHealth(float value)
        {
            if (isDead) return;

            health += value;
            if (health < 0)
            {
                health = 0;
                isDead = true;
                OnDeath?.Invoke();
            }

            OnHealthUpdate(health);
        }

        
    }
}

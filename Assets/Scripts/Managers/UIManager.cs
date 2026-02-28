using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TuringTest
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Health playerHealth;

        [Header("UI Elements")]
        public TMP_Text txtHealth;
        public GameObject gameOverPanel;

        private void Start()
        {
            gameOverPanel.SetActive(false);
        }

        private void OnEnable()
        {
            playerHealth.OnHealthUpdate += OnHealthUpdate;// Subscribe to the C# action, and run our classes version of the method.
            playerHealth.OnDeath += OnDeath;
        }

        private void OnHealthUpdate(float health)
        {
            txtHealth.text = "Health: " + Mathf.Floor(health).ToString();
        }

        private void OnDeath()
        {
            gameOverPanel.SetActive(true);
        }
    }
}

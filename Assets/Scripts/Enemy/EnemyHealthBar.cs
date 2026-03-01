using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private Image healthBar;
    private Transform mainCamera;

    void OnEnable()
    {
        healthBar = GetComponent<Image>();
        mainCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.LookAt(transform.position + mainCamera.forward);
    }

    public void SetHealth(float normalizedHealth)
    {
        healthBar.fillAmount = normalizedHealth;

        if (normalizedHealth > 0.5f)
            healthBar.color = Color.green;
        else if (normalizedHealth > 0.25f)
            healthBar.color = Color.yellow;
        else
            healthBar.color = Color.red;
    }
}
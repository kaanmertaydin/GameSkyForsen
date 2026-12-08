using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }
    void Start()
    {
        playerHealth.OnHealthChanged += RefreshCurrentHealth;    
        RefreshCurrentHealth();
    }

    void RefreshCurrentHealth()
    {
        slider.maxValue = playerHealth.MaxHealth;
        slider.minValue = 0;
        slider.value = playerHealth.CurrentHealth;

    }
    void OnDestroy()
    {
                playerHealth.OnHealthChanged -= RefreshCurrentHealth;    

    }

}

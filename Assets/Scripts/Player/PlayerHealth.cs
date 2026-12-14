using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth;
    public event Action OnHealthChanged;
    public event Action OnDeath;
    public bool isDead = false;
    private int currentHealth;
    [SerializeField] private AudioClip hitClip;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        if(isDead || currentHealth <= 0) return;

        currentHealth = Mathf.Max(0,currentHealth - damageAmount);
        AudioManager.Instance.PlaySFX(hitClip,transform,1f);
        if(currentHealth <= 0)
        {
            isDead = true;
            PlayerOnDeath();
        }
        Refresh();
    }
    public void Revive()
    {
        isDead = false;
        currentHealth = maxHealth;
        Refresh();
    }

    public void PlayerOnDeath()
    {
        OnDeath?.Invoke();
    }

    public void Refresh()
    {
        OnHealthChanged?.Invoke();
    }
}

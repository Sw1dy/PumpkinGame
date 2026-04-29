using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int currentHealth;

    [Header("Death")]
    [SerializeField] private bool reloadSceneOnDeath = true;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public event Action<int, int> HealthChanged;

    private void Awake()
    {
        currentHealth = maxHealth;
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        damage = Mathf.Max(0, damage);
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);

        Debug.Log($"Player took {damage} damage. HP: {currentHealth}/{maxHealth}");

        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        amount = Mathf.Max(0, amount);
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        Debug.Log($"Player healed {amount}. HP: {currentHealth}/{maxHealth}");

        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        Debug.Log("Player died");

        if (reloadSceneOnDeath)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void Kill()
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth = 0;
        HealthChanged?.Invoke(currentHealth, maxHealth);

        Die();
    }
}
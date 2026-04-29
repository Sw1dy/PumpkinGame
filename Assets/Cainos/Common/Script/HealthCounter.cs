using System.Text;
using TMPro;
using UnityEngine;

public class HealthCounter : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text healthText;

    [Header("Heart Style")]
    [SerializeField] private string fullHeart = "♥";
    [SerializeField] private string emptyHeart = "X";
    [SerializeField] private bool addSpaces = true;

    private readonly StringBuilder stringBuilder = new StringBuilder();

    private void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogError("HealthCounter: PlayerHealth не найден на сцене.");
            return;
        }

        if (healthText == null)
        {
            Debug.LogError("HealthCounter: TMP_Text не назначен.");
            return;
        }

        playerHealth.HealthChanged += UpdateHealthText;
        UpdateHealthText(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= UpdateHealthText;
        }
    }

    private void UpdateHealthText(int currentHealth, int maxHealth)
    {
        stringBuilder.Clear();

        for (int i = 0; i < maxHealth; i++)
        {
            if (i < currentHealth)
            {
                stringBuilder.Append(fullHeart);
            }
            else
            {
                stringBuilder.Append(emptyHeart);
            }

            if (addSpaces && i < maxHealth - 1)
            {
                stringBuilder.Append(" ");
            }
        }

        healthText.text = stringBuilder.ToString();
    }
}
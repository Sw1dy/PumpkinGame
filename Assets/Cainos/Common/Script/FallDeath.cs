using UnityEngine;

public class FallDeath : MonoBehaviour
{
    [SerializeField] private float deathY = -20f;

    private PlayerHealth playerHealth;
    private bool isDead;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("FallDeath: на этом объекте нет PlayerHealth.");
        }
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (transform.position.y <= deathY)
        {
            isDead = true;

            Debug.Log($"FallDeath triggered. Player Y = {transform.position.y}");

            if (playerHealth != null)
            {
                playerHealth.Kill();
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
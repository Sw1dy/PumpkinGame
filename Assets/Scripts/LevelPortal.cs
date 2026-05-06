using UnityEngine;

public class LevelPortal : MonoBehaviour
{
    [SerializeField] private LevelCoinProgress coinProgress;
    [SerializeField] private LevelMessageUI messageUI;
    [SerializeField] private bool logBlockedAttempts = true;

    private bool isCompleted;

    private void Awake()
    {
        if (coinProgress == null)
        {
            coinProgress = LevelCoinProgress.Instance;
        }

        if (messageUI == null)
        {
            messageUI = FindFirstObjectByType<LevelMessageUI>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCompleted || !IsPlayer(other))
        {
            return;
        }

        if (coinProgress == null)
        {
            coinProgress = LevelCoinProgress.Instance;
        }

        if (coinProgress == null)
        {
            const string message = "LevelPortal: LevelCoinProgress is missing.";
            Debug.LogWarning(message);
            messageUI?.Show(message);
            return;
        }

        if (coinProgress.IsLevelComplete)
        {
            const string message = "Level completed.";
            isCompleted = true;
            Debug.Log(message);
            messageUI?.Show(message);
            return;
        }

        if (logBlockedAttempts)
        {
            string message = $"Portal locked. Coins: {coinProgress.CollectedCoins}/{coinProgress.MaxCoins}. Need: {coinProgress.RequiredCoins}.";
            Debug.Log(message);
            messageUI?.Show(message);
        }
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.GetComponent<PlayerCollector>() != null ||
               other.GetComponentInParent<PlayerCollector>() != null;
    }
}

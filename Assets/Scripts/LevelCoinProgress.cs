using System.Collections.Generic;
using UnityEngine;

public class LevelCoinProgress : MonoBehaviour
{
    public static LevelCoinProgress Instance { get; private set; }

    [SerializeField, Range(0f, 1f)] private float completionRatio = 0.5f;
    [SerializeField] private bool logProgress = true;

    private readonly HashSet<int> collectedCollectibleIds = new HashSet<int>();

    private int maxCoins;
    private int collectedCoins;

    public int MaxCoins => maxCoins;
    public int CollectedCoins => collectedCoins;

    public int RequiredCoins
    {
        get
        {
            if (maxCoins <= 0)
            {
                return 0;
            }

            if (completionRatio >= 1f)
            {
                return maxCoins;
            }

            return Mathf.Clamp(Mathf.FloorToInt(maxCoins * completionRatio) + 1, 1, maxCoins);
        }
    }

    public bool IsLevelComplete
    {
        get
        {
            if (maxCoins <= 0)
            {
                return false;
            }

            if (completionRatio >= 1f)
            {
                return collectedCoins >= maxCoins;
            }

            return collectedCoins > maxCoins * completionRatio;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RegisterAvailableCoins(int amount)
    {
        amount = Mathf.Max(0, amount);

        if (amount == 0)
        {
            return;
        }

        maxCoins += amount;

        if (logProgress)
        {
            Debug.Log($"Level coin target: {maxCoins}. Need more than half: {RequiredCoins}.");
        }
    }

    public void RegisterCollected(Collectible collectible)
    {
        if (collectible == null)
        {
            return;
        }

        int collectibleId = collectible.GetInstanceID();

        if (!collectedCollectibleIds.Add(collectibleId))
        {
            return;
        }

        collectedCoins += Mathf.Max(0, collectible.Value);

        if (logProgress)
        {
            Debug.Log($"Level coin progress: {collectedCoins}/{maxCoins}. Need: {RequiredCoins}.");
        }
    }
}

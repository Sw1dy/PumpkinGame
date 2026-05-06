using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelCoinProgress : MonoBehaviour
{
    public static LevelCoinProgress Instance { get; private set; }

    [SerializeField] private bool logProgress = true;

    private readonly HashSet<int> collectedCollectibleIds = new HashSet<int>();

    private int maxCoins;
    private int collectedCoins;

    public int MaxCoins => maxCoins;
    public int CollectedCoins => collectedCoins;
    public int RequiredCoins => maxCoins;
    public bool IsLevelComplete => maxCoins > 0 && collectedCoins >= maxCoins;

    public event Action ProgressChanged;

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
            Debug.Log($"Level coin target: {maxCoins}. Need: {RequiredCoins}.");
        }

        ProgressChanged?.Invoke();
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

        ProgressChanged?.Invoke();
    }
}

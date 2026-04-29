using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Collectible coinPrefab;
    [SerializeField] private Collectible bigCoinPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int bigCoinsCount = 2;

    private void Start()
    {
        SpawnCollectibles();
    }

    private void SpawnCollectibles()
    {
        if (coinPrefab == null || bigCoinPrefab == null)
        {
            Debug.LogWarning("Не назначены префабы монет в CoinSpawner.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Не назначены точки спавна в CoinSpawner.");
            return;
        }

        int clampedBigCoinsCount = Mathf.Clamp(bigCoinsCount, 0, spawnPoints.Length);

        Transform[] shuffledPoints = (Transform[])spawnPoints.Clone();
        ShuffleArray(shuffledPoints);

        for (int i = 0; i < shuffledPoints.Length; i++)
        {
            Collectible prefabToSpawn = i < clampedBigCoinsCount
                ? bigCoinPrefab
                : coinPrefab;

            Instantiate(prefabToSpawn, shuffledPoints[i].position, Quaternion.identity);
        }
    }

    private void ShuffleArray(Transform[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Transform temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
}
using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Collectible collectible = other.GetComponent<Collectible>();

        if (collectible != null)
        {
            LevelCoinProgress.Instance?.RegisterCollected(collectible);
            collectible.Collect();
        }
    }
}

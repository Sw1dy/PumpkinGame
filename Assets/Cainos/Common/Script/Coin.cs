using UnityEngine;

public class Coin : Collectible
{
    public override void Collect()
    {
        CoinCounter.Instance.AddCoins(value);
        Destroy(gameObject);
    }
}
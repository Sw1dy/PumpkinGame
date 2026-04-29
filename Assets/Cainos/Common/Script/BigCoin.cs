using UnityEngine;

public class BigCoin : Collectible
{
    private void Reset()
    {
        value = 5;
    }

    public override void Collect()
    {
        CoinCounter.Instance.AddCoins(value);
        Destroy(gameObject);
    }
}
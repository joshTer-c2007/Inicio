using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    private CoinUI coinUI;

    void Start()
    {
        coinUI = FindFirstObjectByType<CoinUI>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (coinUI != null)
            {
                coinUI.AddCoin(value);
            }

            Destroy(gameObject);
        }
    }
}
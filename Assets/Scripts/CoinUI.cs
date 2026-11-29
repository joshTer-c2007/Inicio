using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinText;
    private int coins = 0;

    void Start()
    {
        UpdateUI();
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Monedas: " + coins;
        }
    }
}
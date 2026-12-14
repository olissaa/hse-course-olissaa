using UnityEngine;

public class Task4_TryCountGold : MonoBehaviour
{
    public GameObject[] coins;
    public int goldValue = 5;

    void Start()
    {
        if (TryCountGold(coins, goldValue, out int count))
        {
            Debug.Log("Gold coins: " + count);
        }
        else
        {
            Debug.Log("No gold coins");
        }
    }

    bool TryCountGold(GameObject[] coins, int goldValue, out int count)
    {
        count = 0;

        foreach (GameObject coin in coins)
        {
            CoinData data = coin.GetComponent<CoinData>();

            if (data != null && data.value >= goldValue)
            {
                count++;
            }
        }

        return count > 0;
    }
}

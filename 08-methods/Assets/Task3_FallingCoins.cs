using UnityEngine;

public class Task3_FallingCoins : MonoBehaviour
{
    public GameObject coinPrefab;

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector3 position = new Vector3(
                i * 1.5f - 3f,
                5f,
                0f
            );

            Instantiate(coinPrefab, position, Quaternion.identity);
        }
    }
}
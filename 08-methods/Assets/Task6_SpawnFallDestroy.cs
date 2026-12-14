using UnityEngine;

public class Task6_SpawnFallDestroy : MonoBehaviour
{
    public GameObject coinPrefab;
    int spawnedCount = 8;
    float timer = 0f;

    void Start()
    {
        for (int i = 0; i < spawnedCount; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(-4f, 4f),
                6f,
                Random.Range(-4f, 4f)
            );

            Instantiate(coinPrefab, position, Quaternion.identity);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            int count = FindObjectsByType<Task5_CoinFall>(
                FindObjectsSortMode.None
            ).Length;

            Debug.Log("Coins remaining: " + count);

            timer -= 1f;
        }
    }
}
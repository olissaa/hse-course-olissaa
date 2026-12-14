using UnityEngine;

public class Task2_SpawnRandom : MonoBehaviour
{
    public GameObject coinPrefab;
    int count = 10;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(-5f, 5f),
                1f,
                Random.Range(-5f, 5f)
            );

            Instantiate(coinPrefab, position, Quaternion.identity);
        }

        Debug.Log("Spawned coins: " + count);
    }
}
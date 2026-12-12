
using UnityEngine;
using System.Collections;

public class Task4_Spawner : MonoBehaviour
{
    public GameObject bonusPrefab;

    Coroutine wave;

    void Start()
    {
        wave = StartCoroutine(SpawnWave());
        StartCoroutine(StopAfter());
    }

    IEnumerator SpawnWave()
    {
        while (true)
        {
            Vector3 position = new Vector3(
                Random.Range(-3f, 3f),
                Random.Range(-2f, 2f),
                0f
            );

            Instantiate(bonusPrefab, position, Quaternion.identity);

            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator StopAfter()
    {
        yield return new WaitForSeconds(10f);

        StopCoroutine(wave);

        Debug.Log("Spawning stopped!");
    }
}

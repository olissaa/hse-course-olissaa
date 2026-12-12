
using UnityEngine;

public class Task2_Trap : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trap!");
            Destroy(other.gameObject);
        }
    }
}


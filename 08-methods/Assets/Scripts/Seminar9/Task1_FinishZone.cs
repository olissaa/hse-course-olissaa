
using UnityEngine;

public class Task1_FinishZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            Debug.Log("Level complete!");
            Destroy(other.gameObject);
        }
    }
}

using UnityEngine;

public class Task3_Distance : MonoBehaviour
{
    public Transform user;
    public Transform target;

    void Start()
    {
        float distance = GetDistance(user, target);

        Debug.Log("Distance: " + distance);

        if (distance < 1f)
        {
            Debug.Log("Too close!");
        }
    }

    float GetDistance(Transform a, Transform b)
    {
        return Vector3.Distance(a.position, b.position);
    }
}
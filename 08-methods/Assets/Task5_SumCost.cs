using UnityEngine;

public class Task5_SumCost : MonoBehaviour
{
    public int[] lodCosts = { 100, 50, 20 };

    void Start()
    {
        Debug.Log(SumCost(100, 50, 20));
        Debug.Log(SumCost(lodCosts));
    }

    int SumCost(params int[] costs)
    {
        int sum = 0;

        foreach (int cost in costs)
        {
            sum += cost;
        }

        return sum;
    }
}
using UnityEngine;

public class Task2_ChargeColor : MonoBehaviour
{
    public Renderer indicator;

    void Start()
    {
        int percent = 75;

        indicator.material.color = GetChargeColor(percent);

        Debug.Log("Charge: " + percent + "%");
    }

    Color GetChargeColor(int percent)
    {
        if (percent < 50)
        {
            return Color.red;
        }

        if (percent < 100)
        {
            return Color.yellow;
        }

        return Color.green;
    }
}

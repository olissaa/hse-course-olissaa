
using UnityEngine;

public class Task3_HUD : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.OnScoreChanged += ShowScore;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= ShowScore;
        }
    }

    void ShowScore(int score)
    {
        Debug.Log("Score: " + score);
    }
}


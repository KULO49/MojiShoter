using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreTextManager : MonoBehaviour
{
    public static ScoreTextManager Instance;
    public TextMeshProUGUI scoreText;

    public static int score = 0;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score : " + score;
    }
}
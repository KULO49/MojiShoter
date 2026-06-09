using UnityEngine;
using TMPro;

public class ResultManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI scoreText;

    void Start()
    {
        scoreText.text = "Score : " + ScoreTextManager.score;
    }
}
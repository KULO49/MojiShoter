using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimeScript : MonoBehaviour
{
    public float time = 60f;
    float currentTime;

    public TextMeshProUGUI timerText;

    public float difficultyMultiplier = 1f;

    bool is30 = false;
    bool is10 = false;

    void Start()
    {
        currentTime = time;
        UpdateTimerText();
    }

    void Update()
    {
        currentTime -= Time.deltaTime;

        // 30秒以下で強化
        if (currentTime <= 30f && !is30)
        {
            difficultyMultiplier = 1.5f;
            is30 = true;
        }

        // 10秒以下でさらに強化
        if (currentTime <= 10f && !is10)
        {
            difficultyMultiplier = 2.5f;
            is10 = true;
        }

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            TimeUp();
        }

        UpdateTimerText();
    }

    void UpdateTimerText()
    {
        timerText.text = currentTime.ToString("F2");
    }

    void TimeUp()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("ResultScene");
    }
}
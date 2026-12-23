using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BUttonUIScript : MonoBehaviour
{
    public Button Restart;
    public Button Title;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // if (GameResultData.Results != null)
        // {
        //     ShowResults(GameResultData.Results);
        // }

        Restart.onClick.AddListener(OnRetryClicked);
        Title.onClick.AddListener(OnExitClicked);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnRetryClicked()
    {
        SceneManager.LoadScene("StageScene");
        ScoreTextManager.score = 0;
    }

    private void OnExitClicked()
    {
        SceneManager.LoadScene("TitleScene");
        ScoreTextManager.score = 0;
    }
}

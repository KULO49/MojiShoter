using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public class TitleSceneManager : MonoBehaviour
{
    public List<Image> decolations = new List<Image>();
    public Image TitleLogo;
    public Image StartLogo;

    public float minInterval = 0.5f;
    public float maxInterval = 2f;

    public float fadeTime = 0.5f;
    public float titlefadeTime = 1.0f;
    public float StartfadeTime = 1.5f;
    public float visibleTime = 1.0f;
    bool isLogoShown = false;
    bool isClicked = false;
    public Image fadePanel;

    void Start()
    {
        Color c = fadePanel.color;
        c.a = 0f;
        fadePanel.color = c;

        // 最初は全部透明
        StartCoroutine(TitleLogoFadeIn(TitleLogo));
        StartCoroutine(StartLogoFadeIn(StartLogo));
        foreach (var img in decolations)
        {
            Color col = img.color;
            col.a = 0f;
            img.color = col;

            StartCoroutine(BlinkLoop(img)); // 各Imageごとにループ開始
        }
    }

    void Update()
    {
        if (!isClicked && Input.GetMouseButtonDown(0))
        {
            Debug.Log("Click!");
            isClicked = true;
            StartCoroutine(ClickEffectAndLoad());
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    IEnumerator ClickEffectAndLoad()
    {
        Debug.Log("Effect Start");

        yield return StartCoroutine(ScreenFadeOut());

        SceneManager.LoadScene("StageScene");
    }

    IEnumerator ScreenFadeOut()
    {
        float t = 0f;
        float duration = 1f;

        Color c = fadePanel.color;
        c.a = 0f;
        fadePanel.color = c;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / duration);
            fadePanel.color = c;
            yield return null;
        }
    }

    IEnumerator TitleLogoFadeIn(Image img)
    {
        Color c = img.color;
        c.a = 0f;
        img.color = c;

        yield return new WaitForSeconds(0.5f); 

        yield return StartCoroutine(Fade(img, 0f, 1f, titlefadeTime));
    }

    IEnumerator StartLogoFadeIn(Image img)
    {
        Color c = img.color;
        c.a = 0f;
        img.color = c;

        yield return new WaitForSeconds(1.0f); 

        yield return StartCoroutine(Fade(img, 0f, 1f, StartfadeTime));
        isLogoShown = true;
    }

    IEnumerator BlinkLoop(Image img)
    {
        // ロゴ表示待ち
        yield return new WaitUntil(() => isLogoShown);

        while (!isClicked)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            yield return StartCoroutine(Fade(img, 0f, 1f, fadeTime));

            float t = 0f;
            float duration = visibleTime;

            float speed = Random.Range(1.5f, 3f);
            float offset = Random.Range(0f, 10f);

            while (t < duration)
            {
                t += Time.deltaTime;

                float alpha = Mathf.Lerp(0.7f, 1f,
                    Mathf.PerlinNoise(Time.time * speed + offset, 0f));

                Color c = img.color;
                c.a = alpha;
                img.color = c;

                yield return null;
            }

            yield return StartCoroutine(Fade(img, img.color.a, 0f, fadeTime));
        }
    }

    IEnumerator Fade(Image img, float from, float to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);

            Color c = img.color;
            c.a = a;
            img.color = c;

            yield return null;
        }
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false; // エディター停止
        #else
                Application.Quit(); // ビルド後のゲーム終了
        #endif
            }
}
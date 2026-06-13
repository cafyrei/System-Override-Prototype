using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 0.5f;
    [Header("Canvas to Disable during puzzle")]
    [SerializeField] GameObject[] canvas;

    private void Start()
    {
        SetAlpha(0f);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    public void UnloadScene(string sceneName)
    {
        StartCoroutine(FadeAndUnload(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(1f);

        foreach (GameObject c in canvas)
        {
            if (c != null) 
                c.gameObject.SetActive(false);
        }

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        yield return Fade(0f);
    }

    public void RestartPuzzleScene(string sceneName)
    {
        StartCoroutine(FadeAndRestart(sceneName));
    }

    private IEnumerator FadeAndRestart(string sceneName)
    {
        yield return Fade(1f);

        yield return SceneManager.UnloadSceneAsync(sceneName);
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        yield return Fade(0f);
    }

    private IEnumerator FadeAndUnload(string sceneName)
    {
        yield return Fade(1f);

        foreach (GameObject c in canvas)
        {
            if (c != null) 
                c.gameObject.SetActive(true);
        }

        yield return SceneManager.UnloadSceneAsync(sceneName);

        yield return Fade(0f);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float time = 0f;
        float startAlpha = fadeImage.color.a;
        Color c = fadeImage.color;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float a)
    {
        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }
}
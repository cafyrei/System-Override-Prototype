using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 0.5f;

    Canvas[] canvas;

    private void Start()
    {
        SetAlpha(0f);
         canvas = FindObjectsByType<Canvas>();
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
        yield return StartCoroutine(Fade(1f)); // Fade to black
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        foreach (var c in canvas)
        {
            c.gameObject.SetActive(false);
        }

        yield return StartCoroutine(Fade(0f)); // Fade back in
    }

    public void RestartPuzzleScene(string sceneName)
    {
        StartCoroutine(FadeAndRestart(sceneName));
    }

    private IEnumerator FadeAndRestart(string sceneName)
    {
        yield return StartCoroutine(Fade(1f)); // Fade to black

        yield return SceneManager.UnloadSceneAsync(sceneName);

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        yield return StartCoroutine(Fade(0f)); // Fade back in
    }

    private IEnumerator FadeAndUnload(string sceneName)
    {
        yield return StartCoroutine(Fade(1f)); // Fade to black
        yield return SceneManager.UnloadSceneAsync(sceneName);

        foreach (var c in canvas)
        {
            c.gameObject.SetActive(true);
        }

        yield return StartCoroutine(Fade(0f)); // Fade back in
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
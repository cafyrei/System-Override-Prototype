using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Canvas to Disable during puzzle")]
    [SerializeField] private GameObject[] canvas;

    [SerializeField] private GameObject camera;

    private bool isTransitioning;

    PlayerInputHandler player;
    private void Start()
    {
        SetAlpha(0f);
        player = FindAnyObjectByType<PlayerInputHandler>();
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeAndLoad(sceneName));
    }

    public void TransitionScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeAndSwitch(sceneName));
    }

    public void UnloadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeAndUnload(sceneName));
    }

    public void RestartPuzzleScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeAndRestart(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(1f, true);

        SetWorldCanvasState(false);

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        if (loadOperation != null)
        {
            yield return loadOperation;
        }

        yield return Fade(0f, false);

        isTransitioning = false;
    }

      private IEnumerator FadeAndSwitch(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(1f, true);

        SetWorldCanvasState(false);

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeAndUnload(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(1f, true);

        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (scene.IsValid() && scene.isLoaded)
        {
            AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneName);

            if (unloadOperation != null)
            {
                yield return unloadOperation;
            }
        }

        SetWorldCanvasState(true);
        CanvasManager.Instance.SetCanvasState(true);

        if (!camera.activeInHierarchy)
        {
            camera.SetActive(true);
        }

        yield return Fade(0f, false);

        isTransitioning = false;
    }

    private IEnumerator FadeAndRestart(string sceneName)
    {
        isTransitioning = true;

        Time.timeScale = 1f;

        yield return Fade(1f, true);

        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (scene.IsValid() && scene.isLoaded)
        {
            AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneName);
            CanvasManager.Instance.SetCanvasState(false);

            if (unloadOperation != null)
            {
                yield return unloadOperation;
            }
        }
        else
        {
            Debug.LogWarning("[SceneTransition] Restart skipped unload because scene was not valid/loaded: " + sceneName);
        }

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        CanvasManager.Instance.SetCanvasState(false);

        if (loadOperation != null)
        {
            yield return loadOperation;
        }
        else
        {
            Debug.LogError("[SceneTransition] Failed to reload scene: " + sceneName);
            isTransitioning = false;
            yield break;
        }

        yield return null;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // EventSystemReset();

        yield return Fade(0f, false);

        isTransitioning = false;
    }

    public void SetWorldCanvasState(bool state)
    {
        foreach (GameObject c in canvas)
        {
            if (c == null) continue;

            if (WouldDisableThisTransition(c))
            {
                Debug.LogWarning("Skipped disabling a canvas because it contains the SceneTransition or fade image. Do not put the fade/transition canvas in the canvas array.");
                continue;
            }

            c.SetActive(state);
        }
    }

    private bool WouldDisableThisTransition(GameObject target)
    {
        if (target == gameObject)
            return true;

        if (transform.IsChildOf(target.transform))
            return true;

        if (fadeImage != null && fadeImage.transform.IsChildOf(target.transform))
            return true;

        return false;
    }

    private IEnumerator Fade(float targetAlpha, bool faded)
    {
        if (fadeImage == null)
            yield break;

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

        if (faded)
        {
            SoundManager.PlaySound(SoundType.FADE_SFX);
        }
        
        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float a)
    {
        if (fadeImage == null)
            return;

        Color c = fadeImage.color;
        c.a = a;
        fadeImage.color = c;
    }

    private void RestoreGameplayUIInput()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerInputHandler>();
        }

        if (player != null)
        {
            player.blockGameplayUIInput = false;
            player.EnableMenu();
            player.ClearUITaps();
        }
    }
}
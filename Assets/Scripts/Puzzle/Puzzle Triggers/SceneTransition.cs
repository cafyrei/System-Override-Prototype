// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.SceneManagement;
// using System.Collections;

// public class SceneTransition : MonoBehaviour
// {
//     public Image fadeImage;
//     public float fadeDuration = 0.5f;
//     [Header("Canvas to Disable during puzzle")]
//     [SerializeField] GameObject[] canvas;

//     private void Start()
//     {
//         SetAlpha(0f);
//     }

//     public void LoadScene(string sceneName)
//     {
//         StartCoroutine(FadeAndLoad(sceneName));
//     }

//     public void UnloadScene(string sceneName)
//     {
//         StartCoroutine(FadeAndUnload(sceneName));
//     }

//     private IEnumerator FadeAndLoad(string sceneName)
//     {
//         yield return Fade(1f);

//         foreach (GameObject c in canvas)
//         {
//             if (c != null) 
//                 c.gameObject.SetActive(false);
//         }

//         yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

//         yield return Fade(0f);
//     }

//     public void RestartPuzzleScene(string sceneName)
//     {
//         StartCoroutine(FadeAndRestart(sceneName));
//     }

//     private IEnumerator FadeAndRestart(string sceneName)
//     {
//         yield return Fade(1f);

//         yield return SceneManager.UnloadSceneAsync(sceneName);
//         yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

//         yield return Fade(0f);
//     }

//     private IEnumerator FadeAndUnload(string sceneName)
//     {
//         yield return Fade(1f);

//         foreach (GameObject c in canvas)
//         {
//             if (c != null) 
//                 c.gameObject.SetActive(true);
//         }

//         yield return SceneManager.UnloadSceneAsync(sceneName);

//         yield return Fade(0f);
//     }

//     private IEnumerator Fade(float targetAlpha)
//     {
//         float time = 0f;
//         float startAlpha = fadeImage.color.a;
//         Color c = fadeImage.color;

//         while (time < fadeDuration)
//         {
//             time += Time.deltaTime;
//             c.a = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
//             fadeImage.color = c;
//             yield return null;
//         }

//         SetAlpha(targetAlpha);
//     }

//     private void SetAlpha(float a)
//     {
//         Color c = fadeImage.color;
//         c.a = a;
//         fadeImage.color = c;
//     }
// }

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

    private new GameObject camera;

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

        yield return Fade(1f);

        SetWorldCanvasState(false);

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        if (loadOperation != null)
        {
            yield return loadOperation;
        }

        yield return Fade(0f);

        isTransitioning = false;
    }

    private IEnumerator FadeAndUnload(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(1f);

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

        camera = GameObject.FindGameObjectWithTag("MainCamera");
        if (!camera.activeInHierarchy)
        {
            camera.SetActive(true);
        }

        yield return Fade(0f);

        isTransitioning = false;
    }

    private IEnumerator FadeAndRestart(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(1f);

        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (scene.IsValid() && scene.isLoaded)
        {
            AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneName);

            if (unloadOperation != null)
            {
                yield return unloadOperation;
            }
        }

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        if (loadOperation != null)
        {
            yield return loadOperation;
        }

        yield return Fade(0f);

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

    private IEnumerator Fade(float targetAlpha)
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
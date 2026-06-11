using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance;

    [Header("Loading UI")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Slider slider;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(false);
        }
    }

    public void SwitchToScene(string sceneName)
    {
        Debug.Log("Switching to scene: " + sceneName);

        if (loadingScreen == null || slider == null)
        {
            Debug.LogError("LoadingScreen or Slider is not assigned in the Inspector.");
            return;
        }

        loadingScreen.SetActive(true);
        slider.value = 0f;

        StartCoroutine(SwitchToSceneAsync(sceneName));
    }

    private IEnumerator SwitchToSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            slider.value = asyncLoad.progress / 0.9f;
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        loadingScreen.SetActive(false);
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{

    public static LoadingScreen Instance;
    [SerializeField] GameObject loadingScreen;
    [SerializeField] Slider slider;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        loadingScreen.SetActive(false);
    }

    public void SwitchToScene (string sceneName)
    {
        Debug.Log("Switching to scene: " + sceneName);  
        loadingScreen.SetActive(true);
        slider.value = 0f;
        StartCoroutine(SwitchToSceneAsync(sceneName));

    }

    IEnumerator SwitchToSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            slider.value = asyncLoad.progress;
            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        loadingScreen.SetActive(false);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    // re-find UI references in the new scene
    loadingScreen = GameObject.Find("LoadingScreen");
    slider = GameObject.Find("Slider").GetComponent<Slider>();

    loadingScreen.SetActive(false);
}
}

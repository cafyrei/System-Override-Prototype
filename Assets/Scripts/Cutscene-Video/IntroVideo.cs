using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroVideo : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nextScene = "MainMenu";
    [SerializeField] private GameObject skipButton;

    private bool hasLoaded = false;

    IEnumerator Start()
    {
        skipButton.SetActive(false);

        videoPlayer.loopPointReached += OnVideoFinished;

        yield return new WaitForSeconds(3f);

        skipButton.SetActive(true);
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        LoadMenu();
    }

    public void SkipVideo()
    {
        LoadMenu();
    }

    private void LoadMenu()
    {
        if (hasLoaded) return;

        hasLoaded = true;
        SceneManager.LoadScene(nextScene);
    }
}
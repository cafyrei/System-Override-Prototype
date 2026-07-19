using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class EndingVideo : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nextScene = "MainMenu";
    [SerializeField] private GameObject skipButton;
    [SerializeField] private SceneTransition sceneTransition;

    private bool hasLoaded = false;

    IEnumerator Start()
    {
        if (skipButton != null)
        {
           skipButton.SetActive(false); 
        }
        

        videoPlayer.loopPointReached += OnVideoFinished;

        yield return new WaitForSeconds(3f);

        if (skipButton != null)
        {
           skipButton.SetActive(true); 
        }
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
        sceneTransition.TransitionScene(nextScene);
    }
}
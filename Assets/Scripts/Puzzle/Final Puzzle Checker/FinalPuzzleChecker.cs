using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalPuzzleChecker : MonoBehaviour
{
    public static event Action<bool> done;

    private PlayerMovement player;
    private bool hasCompletedDistrict;

    [Header("Panel for Completing District")]
    [SerializeField] private GameObject panel;

    [Header("Leaderboard Manager")]
    [SerializeField] private LeaderboardsManager leaderboardManager;

    private void OnEnable()
    {
        done += HandlePuzzleDone;
    }

    private void OnDisable()
    {
        done -= HandlePuzzleDone;
    }

    private void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }

        player = FindAnyObjectByType<PlayerMovement>();
    }

    private void HandlePuzzleDone(bool success)
    {
        if (!success) return;
        if (hasCompletedDistrict) return;

        hasCompletedDistrict = true;

        StartCoroutine(LoadCompletionPanel());
    }

    public void ShowPanel()
    {
        if (panel != null)
        {
            CanvasManager.Instance.SetCanvasState(false);
            panel.SetActive(true);

            PlayerScoreManager playerScoreManager = FindAnyObjectByType<PlayerScoreManager>();
            if (playerScoreManager != null)
            {
                playerScoreManager.StopTimer();
            }

            if (leaderboardManager != null)
            {
                _ = leaderboardManager.SubmitPlayerScore();
            }
            
        }
    }

    public void PuzzleFinished(bool success)
    {
        done?.Invoke(success);
    }

    public void ProceedDistrict()
    {
        // This would error if played in stage 1
        LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
        // SceneManager.LoadScene("District-2");
    }

    public void MainMenu()
    {
        LoadingScreen.Instance.SwitchToScene("Main-Menu-Rework");
        // SceneManager.LoadScene("Main_Menu");
    }

    IEnumerator LoadCompletionPanel()
    {
        yield return new WaitForSeconds(1.5f);

        int districtNumber = PlayerPrefs.GetInt("districtNumber");
        districtNumber++;

        PlayerPrefs.SetInt("districtNumber", districtNumber);
        PlayerPrefs.Save();

        Time.timeScale = 0f;
        ShowPanel();

        if (player != null)
        {
            player.SetMovementState(false);
            player.isInPuzzle = true;
        }
        
        if (districtNumber > 3)
        {
            SceneManager.LoadScene("Laboratory");
            yield break;
        }
    }
}
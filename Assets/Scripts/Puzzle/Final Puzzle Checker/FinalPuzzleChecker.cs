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
        LoadingScreen.Instance.SwitchToScene("Main_Menu");
        // SceneManager.LoadScene("Main_Menu");
    }

    IEnumerator LoadCompletionPanel()
    {
        yield return new WaitForSeconds(1.5f);

        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;

        ShowPanel();

        if (PlayerPrefs.GetInt("districtNumber") >= 3)
        {
            EndingCutscene cutscene = FindAnyObjectByType<EndingCutscene>();

            if (cutscene != null)
            {
                cutscene.StartCutscene();
            }
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }

        int districtNumber = PlayerPrefs.GetInt("districtNumber");

        if (districtNumber >= 3)
        {
            PlayerPrefs.SetInt("hasFinishedTheGame", 1);
        }
        else
        {
            PlayerPrefs.SetInt("districtNumber", districtNumber + 1);
        }
        PlayerPrefs.Save();

        if (player != null)
        {
            player.SetMovementState(false);
            player.isInPuzzle = true;
        }
    }
}
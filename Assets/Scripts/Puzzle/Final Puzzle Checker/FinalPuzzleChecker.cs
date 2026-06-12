using UnityEngine;
using System;

public class FinalPuzzleChecker : MonoBehaviour
{
    public static event Action<bool> done;
    PlayerMovement player;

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
        panel.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
    }

    private void HandlePuzzleDone(bool success)
    {
        if (success)
        {
            // Show the final panel
            ShowPanel();

            // Update the district number
            int districtNumber = PlayerPrefs.GetInt("districtNumber");
            PlayerPrefs.SetInt("districtNumber", districtNumber + 1);
            PlayerPrefs.Save();

            // Restrict Player movement
            player.SetMovementState(false);
            player.isInPuzzle = true;

            // Show mouse REAACTIVATE
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ShowPanel()
    {
        panel.SetActive(true);
    }

    public void PuzzleFinished(bool success)
    {
        done?.Invoke(success);
    }

    // BUTTON FUNCTIONS

    public void ProceedDistrict()
    {
        // LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
        LoadingScreen.Instance.SwitchToScene("District-2");
    }

    public void MainMenu()
    {
        LoadingScreen.Instance.SwitchToScene("Main_Menu");
    }
}
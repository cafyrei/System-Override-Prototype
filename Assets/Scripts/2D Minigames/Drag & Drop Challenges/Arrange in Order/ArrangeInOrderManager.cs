using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ArrangeInOrderManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject puzzlePanel;

    [Header("Settings")]
    [SerializeField] private float timeLimit = 30f;


    private bool isRunning;
    private List<ItemSlotPuzzle1> slots = new List<ItemSlotPuzzle1>();

    private void Awake()
    {
        if (timerText == null)
            Debug.LogError("Timer TextMeshProUGUI reference is missing.");

        if (puzzlePanel == null)
            Debug.LogError("Puzzle Panel reference is missing.");

        if (slots == null || slots.Count == 0)
            Debug.LogError("No ItemSlotPuzzle1 references assigned in the inspector.");
    }

    private float currentTime;
    void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.unscaledDeltaTime;

        timerText.text = "Time Left: " + Mathf.Ceil(currentTime);

        if (currentTime <= 0)
            EndPuzzle(false);
    }

    public void StartPuzzle(GameObject enemy = null)
    {
        currentTime = timeLimit;
        isRunning = true;

        Time.timeScale = 1f;

        if (puzzlePanel != null)
            puzzlePanel.SetActive(true);

        slots = new List<ItemSlotPuzzle1>(puzzlePanel.GetComponentsInChildren<ItemSlotPuzzle1>());
    }

    public void SubmitPuzzle()
    {
        bool result = CheckWinCondition();
        EndPuzzle(result);
    }

    private bool CheckWinCondition()
    {
        foreach (ItemSlotPuzzle1 slot in slots)
        {
            if (!slot.IsCorrect())
                return false;
        }

        return true;
    }

    private void EndPuzzle(bool success)
    {

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        if (!success)
        {
            // string sceneName = SceneManager.GetActiveScene().name;

            // SceneTransition transition = FindAnyObjectByType<SceneTransition>();

            // if (transition != null)
            //     transition.RestartPuzzleScene(sceneName);
            // else
            //     SceneManager.LoadScene(sceneName);

            Debug.Log("[ArrangeInOrderManager] Player failed puzzle. Requesting safe reload for current scene.");
            
            isRunning = false;
            return;
        }
    }
}
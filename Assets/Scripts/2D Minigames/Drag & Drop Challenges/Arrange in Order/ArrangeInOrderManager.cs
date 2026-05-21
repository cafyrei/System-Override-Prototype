using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArrangeInOrderManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject puzzlePanel;

    [Header("Settings")]
    [SerializeField] private float timeLimit = 30f;
    private PlayerMovement player;

    private readonly List<ItemSlotPuzzle1> slots = new();

    private float currentTime;
    private bool isRunning;

    private void Awake()
    {

        timerText = puzzlePanel.transform.Find("Timer").GetComponent<TextMeshProUGUI>();
        if (timerText == null)
        {
            Debug.LogError("[ArrangeInOrderManager] TimerText reference is missing.");
        }

        if (puzzlePanel == null)
        {
            Debug.LogError("[ArrangeInOrderManager] PuzzlePanel reference is missing.");
        }
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        StartPuzzle();
    }

    private void Update()
    {
        if (!isRunning)
            return;

        currentTime -= Time.unscaledDeltaTime;

        if (currentTime < 0)
            currentTime = 0;

        if (timerText != null)
        {
            timerText.text = "Time Left: " + Mathf.Ceil(currentTime);
        }

        if (currentTime <= 0)
        {
            EndPuzzle(false);
        }
    }

    public void StartPuzzle()
    {
        if (puzzlePanel == null)
        {
            Debug.LogError("[ArrangeInOrderManager] Cannot start puzzle. PuzzlePanel is missing.");
            return;
        }

        currentTime = timeLimit;
        isRunning = true;

        Time.timeScale = 1f;

        puzzlePanel.SetActive(true);

        SetupSubmitButton();
        FetchSlots();
    }

    private void SetupSubmitButton()
    {
        Transform buttonTransform = puzzlePanel.transform.Find("Execute");

        if (buttonTransform == null)
        {
            Debug.LogError("[ArrangeInOrderManager] Execute button not found.");
            return;
        }

        Button submitButton = buttonTransform.GetComponent<Button>();

        if (submitButton == null)
        {
            Debug.LogError("[ArrangeInOrderManager] Button component missing on execute object.");
            return;
        }

        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(SubmitPuzzle);
    }

    private void FetchSlots()
    {
        slots.Clear();

        ItemSlotPuzzle1[] foundSlots =
            puzzlePanel.GetComponentsInChildren<ItemSlotPuzzle1>(true);

        slots.AddRange(foundSlots);

        if (slots.Count == 0)
        {
            Debug.LogWarning("[ArrangeInOrderManager] No ItemSlotPuzzle1 components found.");
        }
    }

    public void SubmitPuzzle()
    {
        if (!isRunning)
            return;

        bool success = CheckWinCondition();

        EndPuzzle(success);
    }

    private bool CheckWinCondition()
    {
        foreach (ItemSlotPuzzle1 slot in slots)
        {
            if (!slot.IsCorrect())
            {
                return false;
            }
        }

        return true;
    }

    private void EndPuzzle(bool success)
    {
        SceneTransition transition = FindAnyObjectByType<SceneTransition>();

        isRunning = false;

        if (puzzlePanel != null)
        {
            puzzlePanel.SetActive(false);
        }

        if (!success)
        {
            Debug.Log("[ArrangeInOrderManager] Player failed puzzle.");
            string currentPuzzleSceneName = gameObject.scene.name;
            Debug.Log($"[QuizManager] Player failed puzzle. Requesting safe reload for: {currentPuzzleSceneName}");

            if (transition != null)
            {
                transition.RestartPuzzleScene(currentPuzzleSceneName);
            }
            else
            {
                SceneManager.LoadScene(currentPuzzleSceneName);
            }

            return;
        }

        if (transition != null)
        {
            string currentSceneName = gameObject.scene.name;
            transition.UnloadScene(currentSceneName);
        }

        player.SetMovementState(true);

        Debug.Log("[ArrangeInOrderManager] Puzzle completed successfully.");

    }
}
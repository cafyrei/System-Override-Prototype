using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ArrangeInOrderManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject puzzlePanel;

    [Header("Settings")]
    [SerializeField] private float timeLimit = 30f;
    private PlayerMovement player;

    private string doorToOpenID;
    private readonly List<ItemSlotPuzzle1> slots = new();

    private float currentTime;
    private bool isRunning;

    FinalPuzzleChecker checker;

    private void Awake()
    {
        if (puzzlePanel == null)
        {
            Debug.LogError("[ArrangeInOrderManager] PuzzlePanel reference is missing in the Inspector!");
            return;
        }

        Transform timerTransform = puzzlePanel.transform.Find("Timer");
        if (timerTransform != null)
        {
            timerText = timerTransform.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            Debug.LogError("[ArrangeInOrderManager] 'Timer' child object not found under puzzlePanel.");
        }
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        checker = FindAnyObjectByType<FinalPuzzleChecker>();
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
            StartCoroutine(EndPuzzleRoutine(false));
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

        ItemSlotPuzzle1[] foundSlots = puzzlePanel.GetComponentsInChildren<ItemSlotPuzzle1>(true);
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

        if (success)
        {
            if (!string.IsNullOrEmpty(PuzzleSession.doorToOpenID))
            {
                DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
            }

            GameResultBus.Win();
            CanvasManager.Instance.SetCanvasState(true);
        }

        StartCoroutine(EndPuzzleRoutine(success));
    }

    private bool CheckWinCondition()
    {
        bool allCorrect = true;

        foreach (ItemSlotPuzzle1 slot in slots)
        {
            slot.EvaluateSlot();

            if (!slot.IsCorrect())
            {
                allCorrect = false;
            }
        }

        return allCorrect;
    }

    private IEnumerator EndPuzzleRoutine(bool success)
    {
        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        isRunning = false;

        if (!success)
        {
            Debug.Log("[ArrangeInOrderManager] Player failed puzzle.");
            string sceneName = gameObject.scene.name;

            yield return new WaitForSecondsRealtime(1.2f);

            if (puzzlePanel != null)
            {
                puzzlePanel.SetActive(false);
            }

            if (transition != null)
            {
                transition.RestartPuzzleScene(sceneName);
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }

            yield break;
        }

        yield return new WaitForSecondsRealtime(0.8f);

        if (puzzlePanel != null)
        {
            puzzlePanel.SetActive(false);
        }

        if (transition != null)
        {
            string sceneName = gameObject.scene.name;
            transition.UnloadScene(sceneName);
        }

        if (PuzzleSession.isFinalPuzzle)
        {
            if (checker != null)
            {
                checker.PuzzleFinished(true);
            }
            else
            {
                Debug.LogWarning("[ArrangeInOrderManager] Final puzzle completed, but FinalPuzzleChecker was not found.");
            }
        }
        else
        {
            if (player != null)
            {
                player.SetMovementState(true);
                player.isInPuzzle = false;
            }
        }

        PuzzleSession.isFinalPuzzle = false;
    }
}
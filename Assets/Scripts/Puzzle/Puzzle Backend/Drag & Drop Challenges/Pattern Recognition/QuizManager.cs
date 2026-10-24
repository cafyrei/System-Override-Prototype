using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI timerText;
    private List<ItemSlot> activeSlots;
    public GameObject puzzlePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject player;

    private GameObject currentEnemy;

    [Header("Settings")]
    public float timeLimit = 30f;

    private float currentTime;

    private bool isGameOver = false;
    private bool timerStarted = false;

    void Update()
    {
        if (!timerStarted || isGameOver) return;

        if (currentTime > 0)
        {
            currentTime -= Time.unscaledDeltaTime;

            timerText.text =
                "Time Left: " + Mathf.Ceil(currentTime).ToString();
        }
        else
        {
            TimeIsUp();
        }
    }

    public void StartPuzzle(GameObject enemyObject, GameObject panel)
    {
        currentTime = timeLimit;
        currentEnemy = enemyObject;
        puzzlePanel = panel;

        // Get the win and lose panels from the puzzle panel
        winPanel = panel.transform.Find("winPanel").transform.gameObject;
        losePanel = panel.transform.Find("losePanel").transform.gameObject;

        // Immediately set them to false
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        PuzzleInstance instance =
            panel.GetComponent<PuzzleInstance>();


        timerText = panel.transform.Find("Timer").GetComponent<TextMeshProUGUI>();

        timerText.text = "Time Left: " + timeLimit;

        activeSlots = instance.slots;

        UnityEngine.UI.Button submitButton = panel.transform.Find("Execute").GetComponent<UnityEngine.UI.Button>();

        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmitButtonPressed);

        isGameOver = false;
        timerStarted = true;
    }

    void TimeIsUp()
    {
        isGameOver = true;
        timerStarted = false;

        currentTime = 0;
        timerText.text = "TIME'S UP!";

        bool success = EvaluateGame();

        HandleResult(success);
    }

    public void OnSubmitButtonPressed()
    {
        if (isGameOver) return;

        TimeIsUp();
    }

    public bool EvaluateGame()
    {
        int correctCount = 0;

        foreach (ItemSlot slot in activeSlots)
        {
            if (slot.IsCorrect())
                correctCount++;
        }

        return correctCount == activeSlots.Count;
    }

    private void HandleResult(bool success)
    {

        // if (puzzlePanel != null)
        //     puzzlePanel.SetActive(false);

        // Handle Success

        if (success)
        {
            winPanel.SetActive(true);

            PlayerScoreManager playerScoreManager = FindAnyObjectByType<PlayerScoreManager>();
            if (playerScoreManager != null)
            {
                playerScoreManager.AddScore();
            }
            
            UnityEngine.UI.Button proceedButton = winPanel.transform.Find("Proceed").GetComponent<UnityEngine.UI.Button>();

            proceedButton.onClick.RemoveAllListeners();
            proceedButton.onClick.AddListener(WinButton);
        }
        else
        {
            losePanel.SetActive(true);

            PlayerScoreManager playerScoreManager = FindAnyObjectByType<PlayerScoreManager>();
            if (playerScoreManager != null)
            {
                playerScoreManager.SubtractScore();
            }

            UnityEngine.UI.Button retryButton = losePanel.transform.Find("Retry").GetComponent<UnityEngine.UI.Button>();
            
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(LoseButton);
        }
    }

    // Migrated the codes from HandleResult() into two buttons
    public void WinButton()
    {
        // Resumes Time
        Time.timeScale = 1f;

        PlayerMovement2D movement = player.GetComponent<PlayerMovement2D>();

        if (movement != null)
            movement.enabled = true;

        if (currentEnemy != null)
        {
            Destroy(currentEnemy);
        }

        currentEnemy = null;

        winPanel.SetActive(false);
        puzzlePanel.SetActive(false);
    }

    public void LoseButton()
    {
        // Resumes Time
        Time.timeScale = 1f;

        losePanel.SetActive(false);

        string currentPuzzleSceneName = gameObject.scene.name;
        Debug.Log($"[QuizManager] Player failed puzzle. Requesting safe reload for: {currentPuzzleSceneName}");

        CanvasManager.Instance.SetCanvasState(false);

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        if (transition != null)
        {
            Debug.Log("Proper Restart");
            CanvasManager.Instance.SetCanvasState(false);
            transition.RestartPuzzleScene(currentPuzzleSceneName);
        }
        else
        {
            SceneManager.LoadScene(currentPuzzleSceneName);
        }
    }
}
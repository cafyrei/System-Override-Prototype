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
        Time.timeScale = 1f;

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        PlayerMovement2D movement = player.GetComponent<PlayerMovement2D>();

        if (movement != null)
            movement.enabled = true;

        if (!success)
        {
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

            return;
        }
        if (currentEnemy != null)
        {
            Destroy(currentEnemy);
        }

        currentEnemy = null;
    }
}
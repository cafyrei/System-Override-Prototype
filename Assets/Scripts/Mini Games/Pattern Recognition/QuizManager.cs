using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.AI;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public List<ItemSlot> allSlots;
    public GameObject puzzlePanel;
    public GameObject player;
    private GameObject currentEnemy;


    [Header("Settings")]
    public float timeLimit = 30f;

    private float currentTime;

    private bool isGameOver = false;
    private bool timerStarted = false;

    void Start()
    {
        timerText.text = "Time Left: " + timeLimit;
    }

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

    public void StartPuzzle(GameObject enemyObject)
    {
        currentTime = timeLimit;
        currentEnemy = enemyObject;

        isGameOver = false;
        timerStarted = true;

        Debug.Log("Puzzle Started");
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

        foreach (ItemSlot slot in allSlots)
        {
            if (slot.IsCorrect())
            {
                correctCount++;
            }
        }
        return correctCount == allSlots.Count;
    }

    private void HandleResult(bool success)
    {
        Time.timeScale = 1f;

        puzzlePanel.SetActive(false);

        PlayerMovement2D movement =
            player.GetComponent<PlayerMovement2D>();

        player.GetComponent<PlayerMovement2D>().enabled = true;

        if (movement != null)
        {
            movement.enabled = true;
        }

        if (success && currentEnemy != null)
        {
            Destroy(currentEnemy);            
        }

        currentEnemy = null;
    }

}
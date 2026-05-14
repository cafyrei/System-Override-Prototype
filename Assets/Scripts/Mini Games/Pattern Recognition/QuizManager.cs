using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public List<ItemSlot> allSlots;
    // public GameObject resultsPanel;

    [Header("Settings")]
    public float timeLimit = 30f;
    private float currentTime;
    private bool isGameOver = false;

    void Start()
    {
        currentTime = timeLimit;
    }

    void Update()
    {
        if (isGameOver) return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            timerText.text = "Time Left: " + Mathf.Ceil(currentTime).ToString();
        }
        else
        {
            TimeIsUp();
        }
    }

    void TimeIsUp()
    {
        isGameOver = true;
        currentTime = 0;
        timerText.text = "TIME'S UP!";

        // Trigger the check
        EvaluateGame();
    }

    public void OnSubmitButtonPressed()
    {
        if (isGameOver) return;

        Debug.Log("Player submitted answers early!");

        TimeIsUp();
    }

    public void EvaluateGame()
    {
        int correctCount = 0;

        foreach (ItemSlot slot in allSlots)
        {
            // Call that IsCorrect function we talked about!
            if (slot.IsCorrect())
            {
                correctCount++;
                // slot.ShowResult(true); // Turn slot Green
                Debug.Log("Correct");
            }
            else
            {
                // slot.ShowResult(false); // Turn slot Red
                Debug.Log("Wrong Answer");
            }
        }

        Debug.Log("Game Over! Score: " + correctCount + "/" + allSlots.Count);
        // resultsPanel.SetActive(true);
    }
}
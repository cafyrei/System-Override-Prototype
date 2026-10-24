using UnityEngine;

public class PlayerScoreManager : MonoBehaviour
{
    [Header("Score")]
    public int correctAnswer = 100;

    public int playerScore { get; set; }

    float timeElapsed;
    float timePerCheck = 10f;
    public bool stopTimer = false;


    void Start()
    {
        playerScore = 0;
    }

    public void StopTimer()
    {
        stopTimer = true;
        int timePenalty = Mathf.FloorToInt(timeElapsed / timePerCheck);
        SubtractScore(timePenalty);
    }

    void Update()
    {
        if (stopTimer) return;
        timeElapsed += Time.unscaledDeltaTime;
    }

    public void AddScore()
    {
        playerScore += correctAnswer;
        Debug.Log ($"Adding Score: {playerScore}");
    }

    public void SubtractScore(int points = 25)
    {
        playerScore = Mathf.Max(0, playerScore - points);
        Debug.Log ($"Subtracting Score: {playerScore}");
    }
}
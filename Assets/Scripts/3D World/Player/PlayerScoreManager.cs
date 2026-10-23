using UnityEngine;

public class PlayerScoreManager : MonoBehaviour
{
    [Header("Score")]
    public int baseScorePerCorrectAnswer = 100;
    public int hintPenalty = 25;
    public int mistakePenalty = 10;

    [Header("Mission Statistics")]
    public int correctAnswers { get; private set; }
    public int hintsUsed { get; private set; }
    public int mistakes { get; private set; }

    public int playerScore { get; private set; }

    private float missionStartTime;
    private float completionTime;

    public bool missionCompleted { get; private set; }

    public float CompletionTime => completionTime;

    private void Start()
    {
        StartMission();
    }

    public void StartMission()
    {
        correctAnswers = 0;
        hintsUsed = 0;
        mistakes = 0;
        playerScore = 0;

        completionTime = 0f;
        missionStartTime = Time.time;
        missionCompleted = false;
    }

    public void RegisterCorrectAnswer()
    {
        if (missionCompleted) return;

        correctAnswers++;
        playerScore += baseScorePerCorrectAnswer;
    }

    public void RegisterHintUsed()
    {
        if (missionCompleted) return;

        hintsUsed++;
        playerScore = Mathf.Max(0, playerScore - hintPenalty);
    }

    public void RegisterMistake()
    {
        if (missionCompleted) return;

        mistakes++;
        playerScore = Mathf.Max(0, playerScore - mistakePenalty);
    }

    public void CompleteMission()
    {
        if (missionCompleted) return;

        completionTime = Time.time - missionStartTime;
        missionCompleted = true;

        Debug.Log(
            $"Mission Complete! Score: {playerScore} | " +
            $"Correct: {correctAnswers} | Hints: {hintsUsed} | " +
            $"Mistakes: {mistakes} | Time: {completionTime:F2}s"
        );
    }
}
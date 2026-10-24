using UnityEngine;

public class PlayerScoreManager : MonoBehaviour
{
    [Header("Score")]
    public int correctAnswer = 100;
    public int wrongAnswer = 10;

    public int playerScore { get; set; }


    public void AddScore() => playerScore += correctAnswer;

    public void SubtractScore() => playerScore = Mathf.Max(0, playerScore - wrongAnswer);
}
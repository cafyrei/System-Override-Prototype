using System;
using UnityEngine;

public class DataDrone : MonoBehaviour
{
    public static event Action OnCorrectAnswer;

    [Header("Stage")]
    [SerializeField] private DroneStage stage;

    [Header("Answer")]
    [SerializeField] private bool isCorrect;

    public void Hit()
    {
        if (isCorrect)
        {
            OnCorrectAnswer?.Invoke();
            stage.CorrectAnswer(this);
        }
        else
        {
            stage.WrongAnswer(this);
        }
    }
}
using UnityEngine;

public class ObjectiveProgressHandler : MonoBehaviour
{
    private void OnEnable()
    {
        GameResultBus.OnWin += OnMinigameWin;
    }

    private void OnDisable()
    {
        GameResultBus.OnWin -= OnMinigameWin;
    }

    private void OnMinigameWin()
    {
        ObjectiveManager.Instance.NextObjective();
    }
}
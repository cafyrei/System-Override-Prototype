using UnityEngine;

public class FunctionQuizManager : MonoBehaviour
{
    [SerializeField] RepositoryData[] repositoryData;
    bool allCorrect;

    public void CheckCombination ()
    {
        allCorrect = true;
        foreach (var repository in repositoryData)
        {
            if (!repository.isCorrectData)
            {
                allCorrect = false;
            }
        }
        HandlePuzzleWin(allCorrect);
    }

    public void HandlePuzzleWin(bool completed)
    {
        if (!completed) return;
        // Logic about winning here
        ObjectiveManager.Instance.NextObjective();
    }
}

using UnityEngine;

public class ConditionManager : MonoBehaviour
{
    public int setNumber = 0;
    int correctAnswers = 0;
    [SerializeField] GameObject[] questionSets;
    

    void Start ()
    {
        foreach(GameObject question in questionSets)
        {
            question.SetActive(false);
        }
        questionSets[setNumber].SetActive(true);
    }


public void ChangeQuestion(bool correctAnswer)
{
    int requiredCorrectAnswers = Mathf.CeilToInt(questionSets.Length * 2f / 3f);

    if (correctAnswer)
    {
        correctAnswers++;
    }

    Debug.Log($"{correctAnswers}/{questionSets.Length}");

    setNumber++;

    if (setNumber >= questionSets.Length)
    {
        if (correctAnswers >= requiredCorrectAnswers)
        {
            Debug.Log("Puzzle Complete");

            // WIN Implementation
        }
        else
        {
            Debug.Log("Retry Puzzle");

            // RestartPuzzle();
        }

        return;
    }

    for (int i = 0; i < questionSets.Length; i++)
    {
        questionSets[i].SetActive(i == setNumber);
    }
}
}

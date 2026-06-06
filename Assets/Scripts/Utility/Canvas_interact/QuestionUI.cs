using UnityEngine;

public class QuestionUI : MonoBehaviour
{
    QuestionPuzzle puzzle;

    void Awake()
    {
        Debug.Log("QuestionUI Awake: " + gameObject.name);
    }

    public void Init(QuestionPuzzle qp)
    {
        puzzle = qp;
        Debug.Log("Init called on: " + gameObject.name);
    }

    public void Answer(bool value)
    {
        if (QuestionPuzzle.Instance == null)
        {
            Debug.LogError("No active QuestionPuzzle instance found in the scene!");
            return;
        }

        QuestionPuzzle.Instance.Answer(value);
    }
}
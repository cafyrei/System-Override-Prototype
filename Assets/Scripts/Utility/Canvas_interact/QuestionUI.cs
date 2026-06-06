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
        Debug.Log("Button Clicked!");

        if (puzzle == null)
        {
            Debug.LogError("Puzzle reference is null!");
            return;
        }

        puzzle.Answer(value);
    }
}
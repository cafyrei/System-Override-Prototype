
using UnityEngine;

public class QuestionUI : MonoBehaviour
{
    QuestionPuzzle puzzle;

    void Awake()
    {
    }

    public void Init(QuestionPuzzle qp)
    {
        puzzle = qp;
    }

    public void Answer(bool value)
    {

        if (puzzle == null)
        {
            Debug.LogError("Puzzle reference is null!");
            return;
        }

        puzzle.Answer(value);
    }
}
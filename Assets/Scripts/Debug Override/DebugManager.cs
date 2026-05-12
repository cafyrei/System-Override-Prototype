using UnityEngine;
using TMPro;

public class DebugManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI codeText;
    [SerializeField] TMP_InputField answerInput;

    [Header("Problems")]
    [SerializeField] DebugProblem[] problems;

    DebugProblem currentProblem;

    void Start()
    {
        LoadRandomProblem();
    }

    void LoadRandomProblem()
    {
        currentProblem = problems[Random.Range(0, problems.Length)];

        codeText.text = currentProblem.brokenCode;

        answerInput.text = "";
    }

    public void SubmitAnswer()
    {
        string playerAnswer = answerInput.text.Trim();

        if (playerAnswer == currentProblem.correctAnswer)
        {
            Debug.Log("CORRECT");
        }
        else
        {
            Debug.Log("WRONG");
        }
    }
}
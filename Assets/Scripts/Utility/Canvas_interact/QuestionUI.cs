using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionUI : MonoBehaviour
{
    QuestionPuzzle puzzle;

    [Header("Dialogue")]
    [TextArea(2,5)]
    [SerializeField] private string[] dialogueLines;

    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private GameObject questionPanel;
    
    PlayerInputHandler inputHandler;

    private int currentLine;


    void Start()
    {
        inputHandler = FindAnyObjectByType<PlayerInputHandler>();

        if(inputHandler == null) Debug.Log("Input Handler for Question panel is null");
    }

    public void Init(QuestionPuzzle qp)
    {
        puzzle = qp;

        questionPanel.SetActive(false);

        if (dialogueLines.Length > 0)
        {
            dialoguePanel.SetActive(true);
            dialogueText.text = dialogueLines[0];
        }
        else
        {
            ShowQuestion();
        }
    }

    private void Update()
    {
        if (dialoguePanel.activeSelf && inputHandler.AttackTap)
        {
            NextLine();
        }
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            ShowQuestion();
            return;
        }

        dialogueText.text = dialogueLines[currentLine];
    }

    void ShowQuestion()
    {
        dialoguePanel.SetActive(false);
        questionPanel.SetActive(true);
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
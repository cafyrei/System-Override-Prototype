using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionUI : MonoBehaviour
{
    QuestionPuzzle puzzle;

    [Header("Dialogue")]
    [TextArea(2, 5)]

    private Image parentImage;
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject questionPanel;

    PlayerInputHandler inputHandler;

    private int currentLine;

    void Start()
    {
        inputHandler = FindAnyObjectByType<PlayerInputHandler>();
        parentImage = GetComponent<Image>();

        Color c = parentImage.color;
        c.a = 0f;
        parentImage.color = c;

        if (inputHandler == null)
            Debug.Log("Input Handler for Question panel is null");
    }

    public void Init(QuestionPuzzle qp)
    {
        CanvasManager.Instance.SetCanvasState(false);

        puzzle = qp;

        currentLine = 0;

        questionPanel.SetActive(false);
        dialoguePanel.SetActive(true);

        if (dialogueLines.Length > 0)
        {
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
        Color c = parentImage.color;
        c.a = .6f;
        parentImage.color = c;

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

        CanvasManager.Instance.SetCanvasState(true);
    }
}
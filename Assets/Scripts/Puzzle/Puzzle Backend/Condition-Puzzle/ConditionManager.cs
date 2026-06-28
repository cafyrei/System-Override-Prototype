using UnityEngine;
using TMPro;

public class ConditionManager : MonoBehaviour
{
    [Header("Question Sets")]
    [SerializeField] private GameObject[] questionSets;

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Progress")]
    [SerializeField] private float requiredRatio = 2f / 3f;
    [SerializeField] TextMeshProUGUI answerText;

    private int setNumber = 0;
    private int correctAnswers = 0;
    private float timerTime;
    private bool isPuzzleFinished;

    private SceneTransition transition;
    private PlayerMovement player;

    private void Start()
    {
        transition = FindAnyObjectByType<SceneTransition>();
        player = FindAnyObjectByType<PlayerMovement>();

        RestartPuzzle();
    }

    private void Update()
    {
        if (isPuzzleFinished) return;

        timerTime -= Time.deltaTime;
        UpdateTimerText();

        if (timerTime <= 0f)
        {
            RestartPuzzle();
        }
    }

    public void ChangeQuestion(bool correctAnswer)
    {
        if (isPuzzleFinished) return;

        int requiredCorrectAnswers = Mathf.CeilToInt(questionSets.Length * requiredRatio);

        if (correctAnswer)
        {
            correctAnswers++;
        }

        answerText.text = $"Correct Answers: {correctAnswers}/{questionSets.Length}";

        setNumber++;

        if (setNumber >= questionSets.Length)
        {
            if (correctAnswers >= requiredCorrectAnswers)
            {
                PuzzleComplete();
            }
            else
            {
                RestartPuzzle();
            }

            return;
        }

        ShowCurrentQuestion();
    }

    private void ShowCurrentQuestion()
    {
        for (int i = 0; i < questionSets.Length; i++)
        {
            questionSets[i].SetActive(i == setNumber);
        }
    }

    private void RestartPuzzle()
    {
        Debug.Log("Retry Puzzle");

        setNumber = 0;
        correctAnswers = 0;
        timerTime = timeLimit;
        isPuzzleFinished = false;

        ShowCurrentQuestion();
        UpdateTimerText();
    }

    private void PuzzleComplete()
    {
        isPuzzleFinished = true;

        Debug.Log("Condition Puzzle Complete");

        if (CanvasManager.Instance != null)
        {
            CanvasManager.Instance.SetCanvasState(true);
        }

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.NextObjective();
        }

        if (player != null)
        {
            player.SetMovementState(true);
            player.isInPuzzle = false;
        }

        string sceneName = gameObject.scene.name;

        if (transition != null)
        {
            transition.UnloadScene(sceneName);
        }
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(timerTime);
        seconds = Mathf.Max(seconds, 0);

        timerText.text = "Time Left: " + seconds.ToString();
    }
}
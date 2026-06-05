using UnityEngine;
using System.Collections;

public class QuestionPuzzle : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] GameObject boothImage;
    [SerializeField] GameObject[] questionPrefabs;

    GameObject currentQuestion;
    PlayerMovement player;

    public bool hasInteractedWith => isDone;
    public bool isDone;

    bool canAnswer = true;

    public static QuestionPuzzle Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        boothImage.SetActive(false);
    }

    public void Interact()
    {
        if (isDone) return;

        OpenQuiz();
        ShowQuestion();
    }

    void OpenQuiz()
    {
        player.SetMovementState(false);

        boothImage.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ShowQuestion()
    {
        if (currentQuestion == null)
        {
            int index = Random.Range(0, questionPrefabs.Length);

            currentQuestion = Instantiate(questionPrefabs[index]);

            QuestionUI ui = currentQuestion.GetComponentInChildren<QuestionUI>();

            if (ui != null)
            {
                ui.Init(this);
            }
        }

        currentQuestion.SetActive(true);
    }

    public void Answer(bool isCorrect)
    {
        if (!canAnswer || isDone) return;

        canAnswer = false;

        Debug.Log(isCorrect ? "Correct!" : "Wrong!");

        if (isCorrect)
        {
            isDone = true;
            ObjectiveManager.Instance.AddProgress(1);

            CloseQuiz();
        }
        else
        {
            StartCoroutine(NextQuestion());
        }
    }

    IEnumerator NextQuestion()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        Destroy(currentQuestion);

        int index = Random.Range(0, questionPrefabs.Length);

        currentQuestion = Instantiate(questionPrefabs[index]);

        QuestionUI ui = currentQuestion.GetComponentInChildren<QuestionUI>();

        if (ui != null)
        {
            ui.Init(this);
        }
        else
        {
            Debug.LogError("QuestionUI component not found in the prefab!");
        }

        canAnswer = true;
    }

    void CloseQuiz()
    {
        if (currentQuestion != null)
            Destroy(currentQuestion);

        player.SetMovementState(true);

        boothImage.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
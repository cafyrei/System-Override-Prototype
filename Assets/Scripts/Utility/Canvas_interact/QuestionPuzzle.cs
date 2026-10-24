using UnityEngine;
using System.Collections;
using Unity.Cinemachine;
using System.Collections.Generic;

public class QuestionPuzzle : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] GameObject boothImage;
    [SerializeField] GameObject[] questionPrefabs;
    [SerializeField] CinemachineCamera cameraLocation;
    [SerializeField] GameObject[] icons;

    static HashSet<int> answeredQuizzes = new HashSet<int>();

    [Header("Milestone Audio (Optional)")]
    [SerializeField] private AudioClip[] boothClips;

    GameObject currentQuestion;
    PlayerMovement player;
    QuestionUI ui;

    public bool hasInteractedWith => isDone;
    public bool isDone;
    bool canAnswer = true;
    int index;

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        boothImage.SetActive(false);
    }

    public void Interact()
    {
        if (isDone) return;

        SoundManager.PlaySound(SoundType.OPEN_QUIZ, 0.3f);

        cameraLocation.Priority = 5;

        OpenQuiz();
        ShowQuestion();
        player.isInPuzzle = true;
    }

    void OpenQuiz()
    {
        canAnswer = true;
        player.SetMovementState(false, 0f);
        boothImage.SetActive(true);
    }

    void ShowQuestion()
    {
        Debug.Log(answeredQuizzes.Count);
        if (currentQuestion == null)
        {
            if (answeredQuizzes.Count >= questionPrefabs.Length)
            {
                CloseQuiz();
                return;
            }

            index = Random.Range(0, questionPrefabs.Length);

            while (answeredQuizzes.Contains(index))
            {
                index = Random.Range(0, questionPrefabs.Length);
            }

            currentQuestion = Instantiate(questionPrefabs[index]);

            ui = currentQuestion.GetComponentInChildren<QuestionUI>(true);

            if (ui != null)
            {
                ui.Init(this, boothClips);
            }
        }

        if (currentQuestion != null)
        {
            currentQuestion.SetActive(true);
        }
    }

public void Answer(bool isCorrect)
{

    if (isCorrect)
    {

        isDone = true;

        answeredQuizzes.Add(index);

        PlayerScoreManager playerScoreManager = FindAnyObjectByType<PlayerScoreManager>();
        if (playerScoreManager != null)
        {
            playerScoreManager.AddScore();
        }

        ObjectiveManager.Instance.AddPhoneBoothProgress(1);

        SoundManager.PlaySound(SoundType.CORRECT_ANSWER);

        foreach (var icon in icons)
        {
            if (icon != null)
            {
                icon.SetActive(false);
            }
        }
        ui.ShowWinPanel();
    }
    else
    {
        SoundManager.PlaySound(SoundType.INCORRECT_ANSWER);

        PlayerScoreManager playerScoreManager = FindAnyObjectByType<PlayerScoreManager>();
        if (playerScoreManager != null)
        {
            playerScoreManager.SubtractScore();
        }

        ui.ShowFailPanel();
    }
}

    public void CloseQuiz()
    {
        if (currentQuestion != null)
        {
            Destroy(currentQuestion);
            currentQuestion = null;
        }

        cameraLocation.Priority = 0;
        player.SetMovementState(true);
        boothImage.SetActive(false);
        player.isInPuzzle = false;
    }
}
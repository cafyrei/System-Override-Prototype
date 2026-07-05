using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class QuestionPuzzle : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] GameObject boothImage;
    [SerializeField] GameObject[] questionPrefabs;
    [SerializeField] CinemachineCamera cameraLocation;
    [SerializeField] GameObject[] icons;

    // ADDED: Individual booths can now hold their own unique milestone audio clips!
    [Header("Milestone Audio (Optional)")]
    [SerializeField] private AudioClip[] boothClips;

    GameObject currentQuestion;
    PlayerMovement player;
    QuestionUI ui;

    public bool hasInteractedWith => isDone;
    public bool isDone;
    bool canAnswer = true;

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
        if (currentQuestion == null)
        {
            int index = Random.Range(0, questionPrefabs.Length);
            
            currentQuestion = Instantiate(questionPrefabs[index]);
            
            ui = currentQuestion.GetComponentInChildren<QuestionUI>(true);

            // if (PlayerPrefs.GetInt("districtNumber") == 99)
            // {
                if (ui != null)
                {
                    ui.Init(this, boothClips);
                }
            // }

        }

        currentQuestion.SetActive(true);
    }

    public void Answer(bool isCorrect)
    {
        if (!canAnswer || isDone) return;

        canAnswer = false;

        if (isCorrect)
        {
            isDone = true;
            ObjectiveManager.Instance.AddPhoneBoothProgress(1);
            SoundManager.PlaySound(SoundType.CORRECT_ANSWER);

            foreach (var icon in icons)
            {
                icon.SetActive(false);
            }
            ui.ShowWinPanel();
        }
        else
        {
            SoundManager.PlaySound(SoundType.INCORRECT_ANSWER);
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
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

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        boothImage.SetActive(false);
    }

    public void Interact()
    {
        if (isDone) return;
        SoundManager.PlaySound(SoundType.OPEN_QUIZ, 0.3f);

        OpenQuiz();
        ShowQuestion();
        player.isInPuzzle = true;
    }

    void OpenQuiz()
    {
        canAnswer = true;

        player.SetMovementState(false);
        boothImage.SetActive(true);

        Time.timeScale = 0.001f;
    }

    void ShowQuestion()
    {
        if (currentQuestion == null)
        {
            int index = Random.Range(0, questionPrefabs.Length);
            currentQuestion = Instantiate(questionPrefabs[index]);

            // Look for the component in children
            QuestionUI ui = currentQuestion.GetComponentInChildren<QuestionUI>(true);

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

        if (isCorrect)
        {
            isDone = true;
            ObjectiveManager.Instance.AddProgress(1);

            CloseQuiz();
        }
        else
        {
            CloseQuiz();
        }
    }

    void CloseQuiz()
    {
        if (currentQuestion != null)
        {
            Destroy(currentQuestion);
            currentQuestion = null;
        }

        player.SetMovementState(true);
        boothImage.SetActive(false);

        Time.timeScale = 1f;
        player.isInPuzzle = false;
    }

}
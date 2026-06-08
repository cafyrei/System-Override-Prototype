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

        OpenQuiz();
        ShowQuestion();
        player.isInPuzzle = true;
    }

    void OpenQuiz()
    {
        canAnswer = true;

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

            // Look for the component in children
            QuestionUI ui = currentQuestion.GetComponentInChildren<QuestionUI>(true); // 'true' finds even inactive ones

            if (ui != null)
            {
                ui.Init(this);
            }
            else
            {
                Debug.LogError("Could not find QuestionUI on instantiated prefab!");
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
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        player.isInPuzzle = false;
    }

}
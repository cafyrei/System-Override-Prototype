using UnityEngine;
using TMPro;

public class ChallengeTrigger : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private GameObject cannon;
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private GameObject stagePanel;
    [SerializeField] private DroneStage firstStage;
    [SerializeField] private Animator firstQuizAnimator;
    [SerializeField] private CannonController cannonController;
    [SerializeField] private DroneStage droneStage;
    [SerializeField] private DirectionalDoor gateDoor;
    [SerializeField] private HowToPlay tutorialPanel;

    [Header("Preparation")]
    [SerializeField] private float preparationTime = 10f;

    [Header("Timer UI")]
    [SerializeField] private GameObject timerPanel;
    [SerializeField] private TextMeshProUGUI timerText;

    private float timer;
    private bool challengeStarted;
    private bool preparationRunning;

    public int correctAnswers = 0;

    private bool challengeCompleted;

    public void Interact()
    {
        if (challengeStarted)
            return;

        challengeStarted = true;

        if (interactPanel != null)
            interactPanel.SetActive(false);

        CanvasManager.Instance.SetCanvasState(false);

        if (cannon != null)
            cannon.SetActive(true);

        if (tutorialPanel != null)
        {
            tutorialPanel.gameObject.SetActive(true);
            tutorialPanel.OnTutorialFinished = BeginPreparation;
        }
        else
        {
            BeginPreparation();
        }
    }

    private void BeginPreparation()
    {
        if (timerPanel != null)
            timerPanel.SetActive(true);

        timer = preparationTime;
        preparationRunning = true;
        CanvasManager.Instance.SetCanvasState(true);

        UpdateTimerUI();
    }

    private void Update()
    {
        if (!preparationRunning)
            return;


        timer -= Time.deltaTime;

        if (timer < 0f)
            timer = 0f;

        UpdateTimerUI();

        if (timer <= 0f)
        {
            StartQuiz();
        }
    }

    private void StartQuiz()
    {
        preparationRunning = false;

        Debug.Log("Preparation finished!");

        if (stagePanel != null)
        {
            stagePanel.SetActive(true);
        }

        if (timerPanel != null)
            timerPanel.SetActive(false);

        GameObject playerObj = GameObject.FindWithTag("Player");

        if (playerObj != null && cannonController != null)
        {
            cannonController.EnterCannon(playerObj);
        }
        else
        {
            Debug.LogWarning("Player or CannonController is missing.");
        }

        if (firstStage != null)
            firstStage.gameObject.SetActive(true);

        if (firstQuizAnimator != null)
            firstQuizAnimator.SetTrigger("Activate");
    }
    private void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.CeilToInt(timer % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void CheckChallengeState()
    {
        if (!challengeCompleted)
            return;

        if (cannonController.CurrentBullets <= 0 && !challengeCompleted)
        {
            FailChallenge();
        }
    }

    private void FailChallenge()
    {

        challengeCompleted = false;
        Debug.Log("Restart Challenge!");

        if (stagePanel != null)
        {
            stagePanel.SetActive(false);
        }

    }

    public void CorrectAnswer()
    {
        correctAnswers += 1;

        Debug.Log(correctAnswers);

        if (correctAnswers >= 3)
        {
            challengeCompleted = true;

            cannonController.ExitCannon();

            gateDoor.Open();

            return;
        }

    }

    public void OnEnable()
    {
        DataDrone.OnCorrectAnswer += CorrectAnswer;
    }

    public void OnDisable()
    {
        DataDrone.OnCorrectAnswer -= CorrectAnswer;
    }
}
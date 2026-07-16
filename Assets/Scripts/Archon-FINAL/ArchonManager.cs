using UnityEngine;
using UnityEngine.UI;

public class ArchonManager : MonoBehaviour, IInteractable
{
    public enum BossState
    {
        Attacking,
        Vulnerable
    }

    [Header("Boss Phases")]
    [SerializeField] private GameObject[] quizzes;
    [SerializeField] private GameObject[] attacks;

    [Header("Stagger")]
    [SerializeField] private float staggerTime = 15f;
    [SerializeField] private float recoveryTime = 5f;
    [SerializeField] private Slider staggerMeterSlider;

    Color red = Color.red;
    Color green = Color.green;
    Color blue = new Color(0.4431373f, 0.6941177f, 1f);
    Color orange = Color.orange;

    private BossState currentState;
    private int currentPhase = 0;

    private GameObject currentQuiz;

    [SerializeField] PlayerMovement playerMovement;

    // 0 = Empty, 1 = Full
    private float staggerMeter = 0f;

    private void Start()
    {

        foreach (var quiz in quizzes)
        {
            quiz.SetActive(false);
        }

        foreach (var attacks in attacks)
        {
            attacks.SetActive(false);
        }

        StartAttack();

        currentQuiz = quizzes[currentPhase];
    }

    public void Interact()
    {
        Debug.Log("Interact");
        if (currentState != BossState.Vulnerable)
            return;

        quizzes[currentPhase].SetActive(true);
        playerMovement.isInPuzzle = true;
        playerMovement.SetMovementState(false);
        CanvasManager.Instance.SetCanvasState(false);
    }

    private void Update()
    {
        Debug.Log(staggerMeter);
        switch (currentState)
        {
            case BossState.Attacking:

                // Fill meter over 15 seconds
                staggerMeter += Time.deltaTime / staggerTime;
                staggerMeter = Mathf.Clamp01(staggerMeter);

                if (staggerMeter >= 0.75f)
                {
                    staggerMeterSlider.fillRect.GetComponent<Image>().color = orange;
                }
                else
                {
                    staggerMeterSlider.fillRect.GetComponent<Image>().color = blue;
                }
                if (staggerMeter >= 1f)
                {
                    BecomeVulnerable();
                }

                break;

            case BossState.Vulnerable:

                // Drain meter over 15 seconds
                staggerMeter -= Time.deltaTime / recoveryTime;
                staggerMeter = Mathf.Clamp01(staggerMeter);

                staggerMeterSlider.fillRect.GetComponent<Image>().color = red;

                if (staggerMeter <= 0f)
                {
                    Recover();
                }
                break;
        }

        staggerMeterSlider.value = staggerMeter;
    }

    private void StartAttack()
    {
        currentState = BossState.Attacking;

        staggerMeter = 0f;

        attacks[currentPhase].SetActive(true);

        quizzes[currentPhase].SetActive(false);
        playerMovement.isInPuzzle = false;
        playerMovement.SetMovementState(true);
        CanvasManager.Instance.SetCanvasState(true);

        Debug.Log($"Phase {currentPhase + 1} Attack Started");
    }

    private void BecomeVulnerable()
    {
        currentState = BossState.Vulnerable;

        attacks[currentPhase].SetActive(false);

        Debug.Log("Archon Vulnerable!");
    }

    private void Recover()
    {
        Debug.Log("Archon Recovered!");

        if (currentQuiz != null)
        {
            currentQuiz.SetActive(false);
        }

        StartAttack();
    }

    public void QuizSuccess()
    {
        if (currentQuiz != null)
        {
            currentQuiz.SetActive(false);
        }


        currentPhase++;

        currentQuiz = quizzes[currentPhase];

        if (currentPhase >= attacks.Length)
        {
            Debug.Log("Boss Defeated!");
            return;
        }

        StartAttack();
    }

    public void QuizFail()
    {
        Recover();
        quizzes[currentPhase].SetActive(false);
    }

    public float GetStaggerProgress()
    {
        return staggerMeter;
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
    [SerializeField] private GameObject[] archonParts;

    [Header("Stagger")]
    [SerializeField] private float staggerTime = 15f;
    [SerializeField] private float recoveryTime = 5f;
    [SerializeField] private Slider staggerMeterSlider;

    [Header("Shield")] 
    [SerializeField] private GameObject shield;

    [Header("HP BAR")] 
    [SerializeField] private Image hpBar;
    [SerializeField] Sprite[] phaseHPBar;

    [Header("Interact Prompt")]
    [SerializeField] GameObject prompt;

    [Header("Track Player")]
    [SerializeField] Transform archonCore;
    [SerializeField] Transform player;
    [SerializeField] private float lookSpeed = 8f;

    Color red = Color.red;
    Color green = Color.green;
    Color blue = new Color(0.4431373f, 0.6941177f, 1f);
    Color orange = Color.orange;

    private BossState currentState;
    private int currentPhase = 0;

    private GameObject currentQuiz;

    [Header("Miscellaneous")]

    [SerializeField] SceneTransition sceneTransition;

    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] Animator animator;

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

        prompt.SetActive(false);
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
    switch (currentState)
    {
        case BossState.Attacking:

            TrackPlayer();

            staggerMeter += Time.deltaTime / staggerTime;
            staggerMeter = Mathf.Clamp01(staggerMeter);

            if (staggerMeter >= 0.75f)
                staggerMeterSlider.fillRect.GetComponent<Image>().color = orange;
            else
                staggerMeterSlider.fillRect.GetComponent<Image>().color = blue;

            if (staggerMeter >= 1f)
                BecomeVulnerable();

            break;

        case BossState.Vulnerable:

        archonCore.localRotation = Quaternion.Slerp(
            archonCore.localRotation,
            Quaternion.identity,
            lookSpeed * Time.deltaTime
        );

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
        SoundManager.PlaySound(SoundType.SYSTEM_UP);
        SoundManager.PlaySound(SoundType.ARCHON_LASER);
        animator.SetBool("Down", false);
        staggerMeter = 0f;

        shield.SetActive(true);

        attacks[currentPhase].SetActive(true);

        quizzes[currentPhase].SetActive(false);
        playerMovement.isInPuzzle = false;
        playerMovement.SetMovementState(true);
        CanvasManager.Instance.SetCanvasState(true);

        prompt.SetActive(false);
    }

    private void BecomeVulnerable()
    {
        currentState = BossState.Vulnerable;
        SoundManager.PlaySound(SoundType.SYSTEM_DOWN);
        animator.SetBool("Down", true);

        attacks[currentPhase].SetActive(false);
        shield.SetActive(false);

        prompt.SetActive(true);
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
            SoundManager.PlaySound(SoundType.ARCHON_CORRECT);
            SoundManager.PlaySound(SoundType.ARCHON_HIT);
        }

        if (currentPhase >= 3)
        {
            PlayerPrefs.SetInt("hasFinishedTheGame", 1);
            PlayerPrefs.Save();

            sceneTransition.TransitionScene("Ending_Cutscene");
            return;
        }

        if (currentPhase < 3)
        {
            archonParts[currentPhase].SetActive(false);
        }

        currentPhase++;

        currentQuiz = quizzes[currentPhase];
        hpBar.sprite = phaseHPBar[currentPhase];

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
        SoundManager.PlaySound(SoundType.ARCHON_WRONG);
    }

    private void TrackPlayer()
    {
        if (player == null || archonCore == null)
            return;

        Vector3 direction = player.position - archonCore.position;

        // Optional: keep the eye level (don't look up/down)
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        archonCore.rotation = Quaternion.Slerp(
            archonCore.rotation,
            targetRotation,
            lookSpeed * Time.deltaTime
        );
    }
}
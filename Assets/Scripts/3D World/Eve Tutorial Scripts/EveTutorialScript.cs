using UnityEngine;
using UnityEngine.AI;
using Unity.Cinemachine;
using System.Collections;

public class EveTutorialScript : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] Transform player;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] FuturisticPistol futuristicPistol;
    [SerializeField] CinemachineBrain mainCamera;

    [Header("Canvas")]
    [SerializeField] Canvas canvas;

    [Header("Images")]
    [SerializeField] GameObject[] Images;

    [Header("Tutorial Waypoints")]
    [SerializeField] Transform[] tutorialPoints;

    [Header("Cinemachine Camera")]
    [SerializeField] CinemachineCamera cinemachineCamera;

    [Header("Initialize Tutorial")]
    [SerializeField] GameObject dialogue;

    private int index = 0;
    private NavMeshAgent agent;
    private PlayerInputHandler input;

    private bool stepCompleted;
    private bool firstStepDone = false;
    private bool isShowingPoster = false;

    public bool doneShowingPoster = false;

    void Start()
    {
        Bullet.bullseyeHit = 0;
        PlayerMovement.canSprint = false;

        agent = GetComponent<NavMeshAgent>();
        input = FindAnyObjectByType<PlayerInputHandler>();

        cinemachineCamera.Priority = 0;

        SwitchImage();
    }

    void OnEnable()
    {
        if (futuristicPistol != null)
            futuristicPistol.OnShoot += HandleShoot;
    }

    void OnDisable()
    {
        if (futuristicPistol != null)
            futuristicPistol.OnShoot -= HandleShoot;
    }

    void Update()
    {
        if (dialogue != null && dialogue.activeInHierarchy)
            return;

        LookAtPlayer();

        if (!firstStepDone)
        {
            firstStepDone = true;
            StartCoroutine(FocusOnPoster(true));
        }

        switch (index)
        {
            // Move
            case 0:
                TryAdvanceStep();
                break;

            // Jump
            case 1:
                TryAdvanceStep();
                break;

            // Aim and Shoot
            case 2:
                if (Bullet.bullseyeHit >= 5)
                {
                    PlayerMovement.canSprint = true;
                    TryAdvanceStep();
                }
                break;

            // Sprint
            case 3:
                TryAdvanceStep();
                break;

            // Open Skill UI
            case 4:
                TryAdvanceStep();
                break;

            // Cast Skill
            case 5:
                TryAdvanceStep();
                break;

            // Interact
            case 6:
                if (input != null && input.InteractTap)
                {
                    CompleteStep();
                }
                break;
        }
    }

    void HandleShoot()
    {
        if (index != 2)
            return;

        CompleteStep();
    }

    public void CompleteStep()
    {
        if (isShowingPoster)
            return;

        Debug.Log("Step Completed");

        stepCompleted = true;
        doneShowingPoster = false;

        TryAdvanceStep();
    }

    public void ForceCompleteStep()
    {
        if (isShowingPoster)
            return;

        Debug.Log("Step Force Completed");

        stepCompleted = true;
        doneShowingPoster = false;

        NextStep();
    }

    void TryAdvanceStep()
    {
        if (isShowingPoster)
            return;

        if (!stepCompleted)
            return;

        // Normal shooting objective still requires 5 hits
        if (index == 2 && Bullet.bullseyeHit < 5)
            return;

        NextStep();
    }

    void NextStep()
    {
        if (isShowingPoster)
            return;

        int previousIndex = index;

        index++;
        stepCompleted = false;

        Debug.Log("Moving to Step " + index);

        // If player skipped the shooting objective, still unlock sprint
        if (previousIndex == 2)
        {
            PlayerMovement.canSprint = true;
        }

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.NextObjective();
        }

        if (tutorialPoints.Length > index)
        {
            agent.SetDestination(tutorialPoints[index].position);
        }

        SwitchImage();

        if (index < Images.Length)
        {
            StartCoroutine(FocusOnPoster());
        }
        else
        {
            doneShowingPoster = true;
        }
    }

    void LookAtPlayer()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }

    void SwitchImage()
    {
        for (int i = 0; i < Images.Length; i++)
        {
            Images[i].SetActive(i == index);
        }
    }

    IEnumerator FocusOnPoster(bool isFirstPoster = false)
    {
        isShowingPoster = true;
        doneShowingPoster = false;

        if (!isFirstPoster)
        {
            yield return new WaitForSeconds(0.5f);
        }

        playerMovement.SetMovementState(false);
        Time.timeScale = 1f;
        futuristicPistol.SetAimState(false);

        mainCamera.DefaultBlend =
            new CinemachineBlendDefinition(
                CinemachineBlendDefinition.Styles.EaseInOut,
                2f);

        cinemachineCamera.Priority = 3;

        yield return new WaitForSeconds(3f);

        cinemachineCamera.Priority = 0;

        yield return new WaitForSeconds(1.5f);

        mainCamera.DefaultBlend =
            new CinemachineBlendDefinition(
                CinemachineBlendDefinition.Styles.EaseInOut,
                0.05f);

        playerMovement.SetMovementState(true);
        futuristicPistol.SetAimState(true);

        canvas.gameObject.SetActive(true);

        isShowingPoster = false;
        doneShowingPoster = true;
    }
}
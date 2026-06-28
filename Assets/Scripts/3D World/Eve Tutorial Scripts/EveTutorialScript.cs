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
    }

    void OnEnable()
    {
        futuristicPistol.OnShoot += HandleShoot;
    }

    void OnDisable()
    {
        futuristicPistol.OnShoot -= HandleShoot;
    }

    void Update()
    {
        if (dialogue.activeInHierarchy)
            return;

        LookAtPlayer();

        if (!firstStepDone)
        {
            firstStepDone = true;
            StartCoroutine(FocusOnPoster(true));
        }

        switch (index)
        {
            // Move (WASD)
            case 0:
                if (stepCompleted)
                    NextStep();
                break;

            // Jump
            case 1:
                if (stepCompleted)
                    NextStep();
                break;

            // Aim and Shoot
            case 2:
                if (Bullet.bullseyeHit >= 5)
                {
                    if (stepCompleted)
                        NextStep();

                    PlayerMovement.canSprint = true;
                }
                break;

            // Sprint
            case 3:
                if (stepCompleted)
                    NextStep();
                break;

            // Open Skill UI
            case 4:
                if (stepCompleted)
                    NextStep();
                break;

            // Cast Skill
            case 5:
                if (stepCompleted)
                    NextStep();
                break;

            // Interact
            case 6:
                if (input.InteractTap)
                    NextStep();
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
        Debug.Log("Step Completed");

        // Reset this so TriggerPointsScript waits for the NEW poster focus
        doneShowingPoster = false;

        stepCompleted = true;
    }

    void NextStep()
    {
        if (isShowingPoster)
            return;

        index++;

        stepCompleted = false;

        Debug.Log("Moving to Step " + index);

        if (tutorialPoints.Length > index)
        {
            agent.SetDestination(tutorialPoints[index].position);
        }

        SwitchImage();

        if (index < Images.Length)
        {
            StartCoroutine(FocusOnPoster());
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
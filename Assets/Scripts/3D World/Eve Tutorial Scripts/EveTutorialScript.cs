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


    [Header("Images")]
    [SerializeField] GameObject[] Images;

    [Header("Cinemachine Camera")]
    [SerializeField] CinemachineCamera cinemachineCamera;

    [Header("Initialize Tutorial")]
    [SerializeField] GameObject dialogue;

    int index = 0;
    NavMeshAgent agent;
    PlayerInputHandler input;

    bool stepCompleted;
    bool firstStepDone = false;
    float maintainDistance = 5f;


    void Start()
    {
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

    void HandleShoot()
    {
        if (index != 2) return;
        if (!stepCompleted) return;

        // NextStep();
    }

    void FixedUpdate()
    {
        // Get Distance between Eve and Player
        float distance = Vector3.Distance(agent.transform.position, player.position);

        if (distance > maintainDistance)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
        }

        if (!dialogue.activeInHierarchy)
        {
            if (!firstStepDone)
            {
                firstStepDone = true;
                StartCoroutine(FocusOnPoster(true));

            }

            switch (index)
            {
                // WASD
                case 0:
                    {
                        if (stepCompleted)
                            NextStep();
                        break;
                    }
                // JUMP
                case 1:
                    {
                        Debug.Log("Jump Done");
                        if (stepCompleted)
                        {
                            Debug.Log("Next Aim Shoot");
                            NextStep();
                        }
                        break;
                    }
                // Aim and Shoot
                case 2:
                    {
                        if (stepCompleted)
                        {
                            NextStep();
                        }
                        break;
                    }
                // Run
                case 3:
                    {
                        Debug.Log("Sprint ANim");
                        if (stepCompleted)
                            NextStep();
                        break;
                    }
                // Open Skill UI
                case 4:
                    {
                        if (stepCompleted)
                            NextStep();
                        break;
                    }
                // Cast Skill
                case 5:
                    {
                        if (stepCompleted)
                            NextStep();
                        break;
                    }
                // Interact
                case 6:
                    {
                        if (input.InteractTap) // Will change condition soon
                            NextStep();
                        break;
                    }
            }
        }
    }

    public void CompleteStep() => stepCompleted = true;
    void NextStep()
    {
        Debug.Log("Index Up");
        index++;
        stepCompleted = false;

        if (index != Images.Length)
            StartCoroutine(FocusOnPoster());

        SwitchImage();
    }

    void SwitchImage()
    {
        for (int i = 0; i < Images.Length; i++)
        {
            if (index == i)
            {
                Images[i].SetActive(true);
            }
            else
            {
                Images[i].SetActive(false);
            }
        }
    }

    // This focuses the camera on the poster held by Eve
    IEnumerator FocusOnPoster(bool isFirstPoster = false)
    {
        // For the first poster, the camera will not be given an allowance
        if (!isFirstPoster)
        {
            yield return new WaitForSeconds(0.5f); // Gives allowance to players to avoid suddent camera shift
        }

        // Change the camera priority to focus on Eve's poster
        mainCamera.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 2f);
        playerMovement.SetMovementState(false);
        futuristicPistol.SetAimState(false);
        cinemachineCamera.Priority = 3;

        yield return new WaitForSeconds(3);

        cinemachineCamera.Priority = 0;

        yield return new WaitForSeconds(1.5f);

        mainCamera.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.05f);
        playerMovement.SetMovementState(true);
        futuristicPistol.SetAimState(true);
    }
}

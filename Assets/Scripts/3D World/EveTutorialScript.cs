using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using Unity.Cinemachine;
using System.Collections;

public class EveTutorialScript : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] Transform player;
    [SerializeField] PlayerMovement playerMovement;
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
    bool changedPoster;
    bool firstStepDone = false;

    float maintainDistance = 5f;

    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        input = FindAnyObjectByType<PlayerInputHandler>();
        cinemachineCamera.Priority = 0;
    }

    void FixedUpdate()
    {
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
                    if (input.Move.magnitude > 0f && !stepCompleted)
                        NextStep();
                    break;
                }
            // JUMP
            case 1:
                {
                    if (input.Jump && !stepCompleted  && changedPoster)
                        NextStep();
                    break;
                }
            // Aim and Shoot
            case 2:
                {
                    if (input.AimHeld && !stepCompleted)
                    {
                        if (input.Attack && changedPoster)
                            NextStep();
                    }
                    break;
                }
            // Run
            case 3:
                {
                    if (input.Sprint && changedPoster)
                        NextStep();
                    break;
                }
            // Open Skill UI
            case 4:
                {
                    if (input.MenuHeld && !stepCompleted && changedPoster)
                        NextStep();
                    break;
                }
            // Cast Skill
            case 5:
                {
                    if ((input.Ability1Tap || input.Ability2Tap) && !stepCompleted && changedPoster)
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

    void NextStep()
    {
        stepCompleted = true;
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
            changedPoster = false;
            yield return new WaitForSeconds(3); // Gives allowance to players to avoid suddent camera shift
            changedPoster = true;
        }

        mainCamera.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 2f);
        playerMovement.SetMovementState(false);
        cinemachineCamera.Priority = 3;
        
        yield return new WaitForSeconds(3);

        cinemachineCamera.Priority = 0;

        yield return new WaitForSeconds(1.5f);

        mainCamera.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.15f);
        playerMovement.SetMovementState(true);
    }
}

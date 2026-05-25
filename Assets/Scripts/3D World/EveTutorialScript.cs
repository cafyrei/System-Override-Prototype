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

    void Update()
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
                StartCoroutine(FocusOnPoster());
                firstStepDone = true;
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
                    if (input.Jump && !stepCompleted)
                        NextStep();
                    break;
                }
            // Aim and Shoot
            case 2:
                {
                    if (input.AimHeld && !stepCompleted)
                    {
                        if (input.Attack)
                            NextStep();
                    }
                    break;
                }
            // Run
            case 3:
                {
                    if (input.Sprint)
                        NextStep();
                    break;
                }
            // Open Skill UI
            case 4:
                {
                    if (input.MenuHeld && !stepCompleted)
                        NextStep();
                    break;
                }
            // Cast Skill
            case 5:
                {
                    if (input.Ability1Tap || input.Ability2Tap && !stepCompleted)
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
    IEnumerator FocusOnPoster()
    {
        // For the first poster, the camera will not be given an allowance
        if (!firstStepDone)
            yield return new WaitForSeconds(0);
        else
            yield return new WaitForSeconds(3); // Gives allowance to players to avoid suddent camera shift
        
        cinemachineCamera.Priority = 3;
        playerMovement.SetMovementState(false);
        yield return new WaitForSeconds(3);
        cinemachineCamera.Priority = 0;
        playerMovement.SetMovementState(true);
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class EveTutorialScript : MonoBehaviour
{
    [SerializeField] Transform player;

    [Header("Images")]
    [SerializeField] GameObject[] Images;

    int index = 0;
    NavMeshAgent agent;
    PlayerInputHandler input;

    bool stepCompleted;

    float maintainDistance = 5f;

    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        input = FindAnyObjectByType<PlayerInputHandler>();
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
                    if (input.InteractTap)
                        NextStep();
                    break;
                }
        }
    }

    void NextStep()
    {
        stepCompleted = true;
        index++;
        stepCompleted = false;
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
}

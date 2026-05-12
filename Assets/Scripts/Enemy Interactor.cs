using UnityEngine;

public class EnemyInteractor : MonoBehaviour, IInteractable
{
    [SerializeField] InteractionUIManager interactionUI;
    [SerializeField] TimeManipulator time;
    [SerializeField] MouseState mouse;
    [SerializeField] GameObject player;
    [SerializeField] float distanceThreshold = 2f;
    private bool isInteracting = false;

    void Start()
    {
    }

    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, transform.position);

        if (!isInteracting)
        {
            if (distance < distanceThreshold)
            {
                interactionUI.ShowInteractUI();
            }
            else
            {
                interactionUI.SetAllFalse();
            }
        }

    }
    public void Interact()
    {
        // Pressed E

        time.PauseTime();

        isInteracting = true;

        mouse.FreeMouse();
        
        interactionUI.ShowProblemUI();
        Debug.Log("prompt opened");
    }
}

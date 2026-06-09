using Unity.VisualScripting;
using UnityEngine;

public interface IInteractable
{
    void Interact();
}

public class PlayerInteractor : MonoBehaviour
{
    PlayerInputHandler input;
    [SerializeField] private Transform interactorSource;
    public float interactionRange = 2f;
    private IInteractable currentTarget;


    void Awake()
    {
        input = GetComponent<PlayerInputHandler>();

        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");
    }

    void Update()
    {
        if (interactorSource == null || input == null) return;

        if (input.IsTypingInTextBox()) return;

        DetectInteractable();

        if (input.InteractTap && currentTarget != null)
        {
            currentTarget.Interact();
        }

        Debug.DrawRay(interactorSource.position, interactorSource.forward * interactionRange, Color.red);
    }

    void DetectInteractable()
    {
        Ray ray = new Ray(interactorSource.position, interactorSource.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionRange))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                currentTarget = interactable;
            }
            else
            {
                currentTarget = null;
            }
        }
        else
        {
            currentTarget = null;
        }
    }


}

using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    void Interact();
}

public class PlayerInteractor : MonoBehaviour
{
    PlayerInputHandler input;
    public Transform InteractorSource;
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
        if (InteractorSource == null) return;

        DetectInteractable();

        if (input.InteractTap)
        {
            Debug.Log("Tapped");
        }

        if (input.InteractTap && currentTarget != null)
        {
            currentTarget.Interact();
        }

        Debug.DrawRay(InteractorSource.position, InteractorSource.forward * interactionRange, Color.red);
    }

    void DetectInteractable()
    {
        Ray ray = new Ray(InteractorSource.position, InteractorSource.forward);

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

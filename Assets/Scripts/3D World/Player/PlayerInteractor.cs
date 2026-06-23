using UnityEngine;

public interface IInteractable
{
    void Interact();
}

public class PlayerInteractor : MonoBehaviour
{
    private PlayerInputHandler input;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 2f;
    [SerializeField] private LayerMask interactableLayer; 

    private IInteractable currentTarget;

    void Awake()
    {
        input = GetComponent<PlayerInputHandler>();

        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");
    }

    void Update()
    {
        if (input == null || input.IsTypingInTextBox()) return;

        DetectInteractable();

        if (input.InteractTap && currentTarget != null)
        {
            currentTarget.Interact();
        }
    }

    void DetectInteractable()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRadius, interactableLayer);

        if (colliders.Length > 0)
        {
            foreach (var col in colliders)
            {
                if (col.TryGetComponent(out IInteractable interactable))
                {
                    currentTarget = interactable;
                    return;
                }
            }
        }

        currentTarget = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}

using UnityEngine;

public class Interactor : MonoBehaviour
{

    interface IInteractable
    {
        public void Interact();
    }

    public Transform InteractorSource;
    public float InteractRange;
    PlayerInputHandler input;
    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (input.InteractHold)
        {
            Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
            if (Physics.Raycast(r, out RaycastHit hitInfo, InteractRange))
            {
                if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
                {
                    interactObj.Interact();
                }
            }
        }
    }
}

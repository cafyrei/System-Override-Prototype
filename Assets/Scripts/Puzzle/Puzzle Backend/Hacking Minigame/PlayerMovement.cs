using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementMiniGame : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody rb;

    private Vector3 targetPosition;

    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        targetPosition = transform.position;
    }

    private void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            isMoving = true;

            Vector2 mousePos =
                Mouse.current.position.ReadValue();

            Ray ray =
                Camera.main.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                targetPosition = hit.point;
            }
        }
        else
        {
            isMoving = false;
        }
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        Vector3 direction =
            targetPosition - transform.position;

        direction.y = 0;

        if (direction.magnitude > 0.1f)
        {
            rb.MovePosition(
                transform.position +
                direction.normalized *
                moveSpeed *
                Time.fixedDeltaTime
            );
        }
    }

}
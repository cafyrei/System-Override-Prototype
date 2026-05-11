using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInputHandler input;
    private CharacterController controller;

    // Movement
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float acceleration = 10f;

    // Gravity and Jump
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float jumpHeight = 1.5f;

    [SerializeField] private float externalDecay = 5f;
    [SerializeField] private float maxExternalSpeed = 20f;

    // Internal state
    private Vector3 externalVelocity;
    private float verticalVelocity;
    private float currentSpeed;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        controller = GetComponent<CharacterController>();

        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");

        if (controller == null)
            Debug.LogError("CharacterController not found!");
    }

    private void Update()
    {
        Vector2 move = input.Move;
        Vector3 direction = transform.right * move.x + transform.forward * move.y;

        if (direction.sqrMagnitude > 0.01f)
            direction.Normalize();

        // Check if moving backward
        bool isMovingBackward = move.y < 0f;

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Jump 
        if (input.Jump && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Sprint
        float targetSpeed = input.Sprint ? walkSpeed * sprintMultiplier : walkSpeed;

        if (isMovingBackward)
        {
            targetSpeed *= 0.5f; // Reduce speed when moving backward   
        }

        // Smoothly transition to target speed
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime
        );

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Final movement
        Vector3 velocity = direction * currentSpeed;
        velocity.y = verticalVelocity;

        velocity += new Vector3(externalVelocity.x, 0f, externalVelocity.z);
        verticalVelocity += externalVelocity.y;
        externalVelocity.y = 0f;

        controller.Move(velocity * Time.deltaTime);
        float decay = controller.isGrounded ? externalDecay : externalDecay * 0.5f;
        externalVelocity = Vector3.Lerp(externalVelocity, Vector3.zero, decay * Time.deltaTime);
    }

    public void AddExternalVelocity(Vector3 force)
    {
        externalVelocity += force;
        externalVelocity = Vector3.ClampMagnitude(externalVelocity, maxExternalSpeed);
    }

    public Vector3 GetMoveDirection()
    {
        Vector2 move = input.Move;
        Vector3 dir = transform.right * move.x + transform.forward * move.y;

        return dir.sqrMagnitude > 0.01f ? dir.normalized : transform.forward;
    }
}
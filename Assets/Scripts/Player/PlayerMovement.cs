using NUnit.Framework;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInputHandler input;
    private CharacterController controller;
    private PlayerAnimation playerAnimation;
    private Animator animator;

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
        playerAnimation = GetComponent<PlayerAnimation>();
        animator = GetComponent<Animator>();

        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");

        if (controller == null)
            Debug.LogError("CharacterController not found!");
        
        if (playerAnimation == null)
            Debug.LogError("PlayerAnimation not found!");

        if (animator == null)
            Debug.LogError("Animator not found!");
    }

    private void Update()
    {
        Vector2 move = input.Move;
        Vector3 direction = transform.right * move.x + transform.forward * move.y;

        if (direction.sqrMagnitude > 0.01f)
            direction.Normalize();

        // Check if moving backward or forward
        bool isMovingBackward = move.y < 0f;
        // bool isMovingForward = move.y > 0f;

        // Check if moving sidewards
        // bool isMovingRight = move.x > 0f;
        // bool isMovingLeft = move.x < 0f;
        // animator.SetBool("Walk Forward", isMovingForward);
        // animator.SetBool("Walk Backward", isMovingBackward);

        animator.SetFloat("Vertical", move.y, 0.1f, Time.deltaTime);
        animator.SetFloat("Horizontal", move.x, 0.1f, Time.deltaTime);

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Jump
        if (input.Jump && controller.isGrounded)
        {
            Debug.Log("jump pressed");
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }

        // Sprint
        float targetSpeed = input.Sprint ? walkSpeed * sprintMultiplier : walkSpeed;
        animator.SetBool("Run", input.Sprint);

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
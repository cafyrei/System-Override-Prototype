using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInputHandler input;
    private CharacterController controller;
    private PlayerAnimation playerAnimation;
    private Animator animator;

    [Header("Cinemachine Camera")]
    [SerializeField] CameraSwitcher cameraSwitcher;
    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform yawTarget;
    [SerializeField] CinemachineInputAxisController inputAxisController;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float acceleration = 10f;
    public static bool canSprint = true;
    public bool canAim = true;

    [Header("Gravity and Jump")]
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float jumpHeight = 1.5f;

    [SerializeField] private float externalDecay = 5f;
    [SerializeField] private float maxExternalSpeed = 20f;

    [Header("Audio Settings")]
    private float footstepTimer;
    [SerializeField] private float footstepInterval = 0.5f;
    private bool wasGrounded;
    private bool hasJumped;

    // Internal state
    private Vector3 externalVelocity;
    private float verticalVelocity;
    private float currentSpeed;
    private bool canMove = true;

    public bool isInPuzzle = false;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        controller = GetComponent<CharacterController>();
        playerAnimation = GetComponent<PlayerAnimation>();
        animator = GetComponent<Animator>();

        Cursor.lockState = CursorLockMode.Locked;

        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");

        if (controller == null)
            Debug.LogError("CharacterController not found!");

        if (playerAnimation == null)
            Debug.LogError("PlayerAnimation not found!");

        if (animator == null)
            Debug.LogError("Animator not found!");

        canAim = true;
    }

    private void Update()
    {
        Vector2 move = canMove ? input.Move : Vector2.zero;

        Vector3 direction = Vector3.zero;

        if (cameraSwitcher.isAiming)
        {
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            forward.y = 0;
            right.y = 0;
            direction = right * move.x + forward * move.y;
        }
        else
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0;
            right.y = 0;
            direction = right * move.x + forward * move.y;
        }

        if (cameraSwitcher.isAiming)
        {
            Vector3 lookDirection = yawTarget.forward;
            lookDirection.y = 0;

            if (lookDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
        else if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();
            if (direction.sqrMagnitude > 0.001f && controller.isGrounded)
            {
                footstepTimer -= Time.deltaTime;

                if (footstepTimer <= 0f)
                {
                    SoundManager.PlaySound(SoundType.LOCOMOTION, Random.Range(0.5f, 1f));

                    footstepTimer = input.Sprint
                        ? footstepInterval * 0.6f
                        : footstepInterval;
                }
            }
            else
            {
                footstepTimer = 0f;
            }

            Quaternion toRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, 10f * Time.deltaTime);
        }

        // Jumping
        if (canMove && input.Jump && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            hasJumped = true;

            SoundManager.PlaySound(SoundType.JUMP, Random.Range(0.5f, 1f));

            animator.SetTrigger("Jump");
        }

        bool justLanded = !wasGrounded && controller.isGrounded;

        if (justLanded && hasJumped)
        {
            SoundManager.PlaySound(SoundType.LAND, Random.Range(0.5f, 1f));

            hasJumped = false;
        }

        wasGrounded = controller.isGrounded;

        // --- FIXED BACKWARD DETECTION LOGIC ---
        // Instead of checking raw user input, we check if the world direction matches the player's physical orientation.
        bool isMovingBackward = false;
        if (direction.sqrMagnitude > 0.001f)
        {
            // Vector3.Dot returns a negative value if the movement direction opposes the player's body facing direction
            float movementDot = Vector3.Dot(transform.forward, direction.normalized);
            isMovingBackward = movementDot < -0.1f;
        }

        animator.SetFloat("Vertical", move.y, 0.4f, Time.deltaTime);
        animator.SetFloat("Horizontal", move.x, 0.4f, Time.deltaTime);

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Sprint
        float targetSpeed;

        if (canSprint)
        {
            targetSpeed = input.Sprint ? walkSpeed * sprintMultiplier : walkSpeed;
            animator.SetBool("Run", input.Sprint && !direction.Equals(Vector3.zero));
        }
        else
        {
            targetSpeed = walkSpeed;
        }

        if (isMovingBackward)
        {
            targetSpeed *= 0.5f;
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
        Vector2 move = canMove ? input.Move : Vector2.zero;
        Vector3 direction = Vector3.zero;

        if (cameraSwitcher != null && cameraSwitcher.isAiming)
        {
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            forward.y = 0;
            right.y = 0;
            direction = right * move.x + forward * move.y;
        }
        else if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0;
            right.y = 0;
            direction = right * move.x + forward * move.y;
        }
        else
        {
            direction = transform.forward;
        }

        return direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
    }

    public void SetMovementState(bool state)
    {
        Cursor.visible = !state;
        Cursor.lockState = !state ? CursorLockMode.None : CursorLockMode.Locked; // Release Mouse | Hide Mouse

        if (PlayerPrefs.GetInt("districtNumber") == 0) // 0 == 0 if tutorial stage, 1 == 0 if stage 1
        {
            return;
        }
        else
        {
            Time.timeScale = state ? 1f : 0f; // If True, Resume world time. If False, Pause world time
        }
    
        canMove = state;
        canAim = state;

        if (!canAim)
        {
            cameraSwitcher.isAiming = false;
        }
    

    }
}
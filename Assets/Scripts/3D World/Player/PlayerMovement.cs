using Unity.Cinemachine;
using UnityEngine;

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

    [Header("Gravity and Jump")]
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float jumpHeight = 1.5f;

    [SerializeField] private float externalDecay = 5f;
    [SerializeField] private float maxExternalSpeed = 20f;

    [Header("Audio Clips")]
    [SerializeField] AudioClip[] jumpSound;
    [SerializeField] AudioClip landSound;
    [SerializeField] AudioClip[] walkSound;

    [Header("Audio Settings")]
    private float footstepTimer;
    [SerializeField] private float footstepInterval = 0.5f;
    private bool wasGrounded;
    private bool hasJumped;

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

        Cursor.lockState = CursorLockMode.Locked;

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
                    SoundManager.instance.PlayRandomSoundFXClip(
                        walkSound,
                        transform,
                        Random.Range(0.3f, 0.5f)
                    );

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
        if (input.Jump && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            hasJumped = true;

            SoundManager.instance.PlayRandomSoundFXClip(
                jumpSound,
                transform,
                Random.Range(0.5f, 0.8f)
            );

            animator.SetTrigger("Jump");
        }

        bool justLanded = !wasGrounded && controller.isGrounded;

        if (justLanded && hasJumped)
        {
            SoundManager.instance.PlaySoundFXClip(
                landSound,
                transform,
                Random.Range(0.4f, 0.7f)
            );

            hasJumped = false;
        }

        wasGrounded = controller.isGrounded;

        // Check if moving backward or forward
        bool isMovingBackward = move.y < 0f;

        animator.SetFloat("Vertical", move.y, 0.4f, Time.deltaTime);
        animator.SetFloat("Horizontal", move.x, 0.4f, Time.deltaTime);

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // Sprint
        float targetSpeed = input.Sprint ? walkSpeed * sprintMultiplier : walkSpeed;
        animator.SetBool("Run", input.Sprint && !direction.Equals(Vector3.zero));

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

    public void SetMovementState(bool canMove)
    {
        this.enabled = canMove;

        if (inputAxisController != null)
        {
            inputAxisController.enabled = canMove;
        }

        Cursor.visible = !canMove;
        
        Cursor.lockState = canMove ? CursorLockMode.Locked : CursorLockMode.None;

        if (!canMove)
        {
            currentSpeed = 0f;
            externalVelocity = Vector3.zero;
            verticalVelocity = controller.isGrounded ? -2f : 0f;
        }

        if (animator != null)
        {
            animator.SetFloat("Vertical", 0f);
            animator.SetFloat("Horizontal", 0f);
            animator.SetBool("Run", false);
        }
    }
}
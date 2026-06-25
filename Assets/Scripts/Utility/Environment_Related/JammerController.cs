using UnityEngine;
using Unity.Cinemachine;

public class JammerController : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform pivotPoint;
    [SerializeField] private CinemachineCamera cannonAimCamera;
    [SerializeField] private GameObject overridePanel;
    [SerializeField] private OverrideEmitter overrideEmitter;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 30f;

    private bool isBeingUsed;
    private bool exitLocked;

    private PlayerMovement currentPlayer;
    private PlayerInputHandler currentPlayerInput;

    private float currentPitch;

    void Start()
    {
        if (overridePanel != null)
            overridePanel.SetActive(false);

        currentPitch = pivotPoint.localEulerAngles.x;
    }

    public void Interact()
    {
        if (isBeingUsed || exitLocked)
            return;

        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
            EnterCannon(player);
    }

    void EnterCannon(GameObject player)
    {
        CanvasManager.Instance.SetCanvasState(false);

        currentPlayer = player.GetComponent<PlayerMovement>();
        currentPlayerInput = player.GetComponent<PlayerInputHandler>();

        if (currentPlayer == null || currentPlayerInput == null)
            return;

        currentPlayer.SetMovementState(false);

        if (cannonAimCamera != null)
            cannonAimCamera.Priority = 5;

        isBeingUsed = true;
        exitLocked = false;
    }

    void ExitCannon()
    {
        isBeingUsed = false;
        exitLocked = true;

        CanvasManager.Instance.SetCanvasState(true);

        if (cannonAimCamera != null)
            cannonAimCamera.Priority = 0;

        if (overridePanel != null)
            overridePanel.SetActive(false);

        if (currentPlayer != null)
            currentPlayer.SetMovementState(true);

        currentPlayer = null;
        currentPlayerInput = null;
    }

    void Update()
    {
        if (exitLocked)
        {
            GameObject player = GameObject.FindWithTag("Player");

            if (player != null)
            {
                PlayerInputHandler input = player.GetComponent<PlayerInputHandler>();

                if (input != null && !input.InteractTap)
                    exitLocked = false;
            }

            return;
        }

        if (!isBeingUsed || currentPlayerInput == null)
            return;

        if (overridePanel.activeSelf)
        {
            if (currentPlayerInput.Ability2Tap)
            {
                overridePanel.SetActive(false);
            }

            return;
        }

        HandleRotation();

        if (currentPlayerInput.InteractTap || currentPlayerInput.EscapeTap)
        {
            ExitCannon();
            return;
        }

        if (currentPlayerInput.Ability1Tap && !overrideEmitter.overrideSuccess)
        {
            overridePanel.SetActive(true);
        }
    }

    void HandleRotation()
    {
        Vector2 look = currentPlayerInput.Look;

        // Horizontal rotation
        pivotPoint.Rotate(
            Vector3.up,
            look.x * rotationSpeed * Time.deltaTime,
            Space.World);

        // Vertical rotation
        currentPitch -= look.y * rotationSpeed * Time.deltaTime;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        Vector3 angles = pivotPoint.localEulerAngles;
        angles.x = currentPitch;
        pivotPoint.localEulerAngles = angles;
    }
}
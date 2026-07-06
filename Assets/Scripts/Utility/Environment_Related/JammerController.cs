using UnityEngine;
using Unity.Cinemachine;

public class JammerController : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform pivotPoint;
    [SerializeField] private CinemachineCamera cannonAimCamera;
    [SerializeField] private GameObject overridePanel;
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private GameObject playerGameObject;
    [SerializeField] private GameObject lowPowerPanel;
    [SerializeField] private OverrideEmitter overrideEmitter;
    [SerializeField] private DataCorePlacement dataCore;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 30f;

    private bool isBeingUsed;
    private bool exitLocked;

    private PlayerMovement currentPlayer;
    private PlayerInputHandler currentPlayerInput;

    private float currentPitch;

    private void Start()
    {
        if (overridePanel != null)
            overridePanel.SetActive(false);

        if (instructionPanel != null)
            instructionPanel.SetActive(false);

        UpdatePanels();

        currentPitch = pivotPoint.localEulerAngles.x;
    }

    public void Interact()
    {
        if (dataCore == null || dataCore.dataCoreLoad < 100)
            return;

        if (isBeingUsed || exitLocked)
            return;

        playerGameObject.SetActive(false);
        

        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
            EnterJammer(player);
    }

    private void EnterJammer(GameObject player)
    {
        CanvasManager.Instance.SetCanvasState(false);
        instructionPanel.SetActive(true);

        currentPlayer = player.GetComponent<PlayerMovement>();
        currentPlayerInput = player.GetComponent<PlayerInputHandler>();

        if (currentPlayer == null || currentPlayerInput == null)
            return;

        currentPlayer.SetMovementState(false);

        if (cannonAimCamera != null)
            cannonAimCamera.Priority = 5;

        isBeingUsed = true;
        exitLocked = true;
    }

    private void ExitJammer()
    {
        isBeingUsed = false;
        exitLocked = false;

        playerGameObject.SetActive(true);

        CanvasManager.Instance.SetCanvasState(true);

        if (cannonAimCamera != null)
            cannonAimCamera.Priority = 0;

        if (overridePanel != null)
            overridePanel.SetActive(false);
        
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(false);
        }

        if (currentPlayer != null)
            currentPlayer.SetMovementState(true);

        currentPlayer = null;
        currentPlayerInput = null;
    }

    private void Update()
    {
        UpdatePanels();

        if (dataCore == null || dataCore.dataCoreLoad < 100)
            return;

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

        // Override UI is open
        if (overridePanel != null && overridePanel.activeSelf)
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
            ExitJammer();
            return;
        }

        if (currentPlayerInput.Ability1Tap && !overrideEmitter.overrideSuccess)
        {
            overridePanel.SetActive(true);
            instructionPanel.SetActive(false);
        }
    }

    private void HandleRotation()
    {
        Vector2 look = currentPlayerInput.Look;

        pivotPoint.Rotate(
            Vector3.up,
            look.x * rotationSpeed * Time.deltaTime,
            Space.World);

        currentPitch -= look.y * rotationSpeed * Time.deltaTime;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        Vector3 angles = pivotPoint.localEulerAngles;
        angles.x = currentPitch;
        pivotPoint.localEulerAngles = angles;
    }

    private void UpdatePanels()
    {
        bool hasPower = dataCore != null && dataCore.dataCoreLoad >= 100;

        if (lowPowerPanel != null)
            lowPowerPanel.SetActive(!hasPower);

        if (interactPanel != null)
            interactPanel.SetActive(hasPower);
    }

    public void CloseOverridePanel()
    {
        if (overridePanel != null)
            overridePanel.SetActive(false);
        if (instructionPanel != null)
            instructionPanel.SetActive(true);
    }
}
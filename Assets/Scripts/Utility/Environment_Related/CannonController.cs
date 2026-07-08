using UnityEngine;
using Unity.Cinemachine;
using TMPro;

public class CannonController : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform pivotPoint;
    [SerializeField] private CinemachineCamera cannonAimCamera;
    [SerializeField] private CinemachineCamera cannonInitialCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject cannonballPrefab;
    [SerializeField] private GameObject cannonViewPanel;
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private GameObject playerPolySurface;
    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private ChallengeTrigger challengeTrigger;
    [SerializeField] private TextMeshProUGUI bulletCountText;


    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 30f;

    [Header("Combat")]
    [SerializeField] private int bullets;
    public int CurrentBullets => bullets;
    [SerializeField] private float shootForce = 50f;
    [SerializeField] private float cannonballMass = 1f;
    [SerializeField] private float fireRate = 1.5f;

    [Header("Trajectory Settings")]
    [SerializeField] private int resolution = 30;
    [SerializeField] private float timeStep = 0.1f;

    private bool isBeingUsed;
    private PlayerMovement currentPlayer;
    private PlayerInputHandler currentPlayerInput;
    private bool exitLocked;

    private float currentPitch = 0f;
    private float currentYaw = 0f;
    private float nextFireTime = 0f;

    void Start()
    {
        if (cannonViewPanel != null)
            cannonViewPanel.SetActive(false);

        if (trajectoryLine != null)
            trajectoryLine.enabled = false;

        bullets = 0;

        currentYaw = pivotPoint.localEulerAngles.y;
        currentPitch = pivotPoint.localEulerAngles.x;
    }

    public void Interact()
    {
        // If the exit is locked or we are already using it, do nothing
        if (isBeingUsed || exitLocked) return;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            EnterCannon(playerObj);
        }
    }

    public void EnterCannon(GameObject player)
    {
        if (isBeingUsed) return;

        CanvasManager.Instance.SetCanvasState(false);

        interactPanel.SetActive(false);
        playerPolySurface.SetActive(false);

        currentPlayer = player.GetComponent<PlayerMovement>();
        currentPlayerInput = player.GetComponent<PlayerInputHandler>();

        if (currentPlayer == null || currentPlayerInput == null)
        {
            Debug.LogError("Player components missing from the interacting object!");
            return;
        }

        exitLocked = true;

        if (cannonViewPanel != null) cannonViewPanel.SetActive(true);
        currentPlayer.SetMovementState(false);

        if (cannonInitialCamera != null) cannonInitialCamera.Priority = 5;
        if (trajectoryLine != null) trajectoryLine.enabled = true;

        isBeingUsed = true;
    }

    public void ExitCannon()
    {
        exitLocked = false;
        isBeingUsed = false;

        if (cannonAimCamera != null)
        {
            cannonAimCamera.Priority = 0;
        }

        if (cannonInitialCamera != null)
        {
            cannonInitialCamera.Priority = 0;
        }

        if (trajectoryLine != null)
        {
            trajectoryLine.enabled = false;
        }

        if (currentPlayer != null)
        {
            currentPlayer.SetMovementState(true);
            currentPlayer = null;
        }

        if (cannonViewPanel != null)
        {
            cannonViewPanel.SetActive(false);
        }

        CanvasManager.Instance.SetCanvasState(true);

        interactPanel.SetActive(true);
        playerPolySurface.SetActive(true);

        currentPlayerInput = null;
    }

    void Update()
    {
        if (exitLocked)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                var input = playerObj.GetComponent<PlayerInputHandler>();
                if (input != null && !input.InteractTap)
                {
                    exitLocked = false;
                }
            }
            return;
        }

        if (!isBeingUsed || currentPlayerInput == null)
            return;

        HandleRotation();

        challengeTrigger.CheckChallengeState();

        if (currentPlayerInput.InteractTap || currentPlayerInput.EscapeTap)
        {
            Debug.Log("Destroy Line");
            ExitCannon();
            return;
        }

        if (currentPlayerInput.AimHeld)
        {
            if (cannonInitialCamera != null) cannonInitialCamera.Priority = 0;
            if (cannonAimCamera != null) cannonAimCamera.Priority = 5;

            if (trajectoryLine != null) trajectoryLine.enabled = true;
            DrawTrajectory();
        }
        else
        {
            if (cannonInitialCamera != null) cannonInitialCamera.Priority = 5;
            if (cannonAimCamera != null) cannonAimCamera.Priority = 0;

            if (trajectoryLine != null)
            {
                trajectoryLine.positionCount = 0;
            }
        }

        if (currentPlayerInput.AttackTap && Time.time >= nextFireTime)
        {
            if (bullets > 0)
            {
                Shoot();
            }
        }

        if (bulletCountText != null)
        {
            bulletCountText.text = $"Bullets Left: {bullets}";
        }
    }

    void ResetExitLock()
    {
        exitLocked = false;
    }

    void HandleRotation()
    {
        Vector2 lookInput = currentPlayerInput.Look;

        float horizontal = lookInput.x * rotationSpeed * Time.deltaTime;
        pivotPoint.Rotate(Vector3.up, horizontal, Space.World);

        float vertical = lookInput.y * rotationSpeed * Time.deltaTime;

        currentPitch -= vertical;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        pivotPoint.localRotation = Quaternion.Euler(
            pivotPoint.localRotation.eulerAngles.x,
            pivotPoint.localRotation.eulerAngles.y,
            currentPitch
        );
    }

    void DrawTrajectory()
    {
        if (trajectoryLine == null || firePoint == null) return;

        trajectoryLine.positionCount = resolution;
        Vector3 startingPosition = firePoint.position;

        Vector3 startingVelocity = firePoint.forward * (shootForce / cannonballMass);

        for (int i = 0; i < resolution; i++)
        {
            float t = i * timeStep;
            Vector3 pointPosition = startingPosition + startingVelocity * t + 0.5f * Physics.gravity * t * t;
            trajectoryLine.SetPosition(i, pointPosition);
        }
    }

    void Shoot()
    {
        if (cannonballPrefab == null || firePoint == null)
            return;

        nextFireTime = Time.time + fireRate;

        GameObject ball = Instantiate(cannonballPrefab, firePoint.position, firePoint.rotation);
        SoundManager.PlaySound(SoundType.CANNON_SFX);

        bullets--;

        if (bullets < 0)
            bullets = 0;

        if (ball.TryGetComponent(out Rigidbody rb))
        {
            rb.mass = cannonballMass;
            rb.AddForce(firePoint.forward * shootForce, ForceMode.Impulse);
        }
    }


    public void LoadBullet(int amount)
    {
        bullets += amount;
        Debug.Log($"Cannon loaded! Current bullets: {bullets}");

        // Optional: Play a loading sound effect here if you have one
        // SoundManager.PlaySound(SoundType.LOAD_CANNON_SFX);
    }
}
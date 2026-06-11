using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using Unity.Cinemachine;

public class EnemyAI : MonoBehaviour
{
    #region Variable Declarations

    [Header("References")]
    [SerializeField] Transform playerTransform;
    NavMeshAgent navAgent;
    Animator animator;
    EnemyHealth enemyHealth;
    Rigidbody rb;
    PuzzleValidator puzzleValidator;
    PuzzleRandomizer puzzleRandomizer;

    [Header("Layers")]
    [SerializeField] LayerMask terrainLayer;
    [SerializeField] LayerMask playerLayerMask;
    [SerializeField] LayerMask enemyLayerMask;

    [Header("Patrol Settings")]
    public float patrolRadius = 10f;
    public Vector3 currentPatrolPoint;
    public bool hasPatrolPoint;

    [Header("Combat Settings")]
    public float attackCooldown = 1f;
    public bool isOnAttackCooldown;
    public float damage;
    public float attackRange = 1.8f;
    public float stopDistance = 2.2f;
    public int attackType; // 0 for Melee, 1 for Ranged
    private float uniqueAngle;
    
    [SerializeField] Transform bulletLocation;
    [SerializeField] GameObject bulletPrefab;

    [Header("Detection Ranges")]
    public float visionRange = 20f;
    public float engagementRange = 5f;

    public bool isPlayerVisible;
    public bool isPlayerInRange;

    [Header("Override Settings")]
    public bool isOverridden;
    [SerializeField] GameObject overridePanelUI;
    GameObject puzzle;
    GameObject overrideProblemUI;
    GameObject overrideSolutionUI;
    private bool wantToOverride;
    private Canvas canvas;

    [Header("Override Settings")]
    [SerializeField] private float overrideAngle = 45f;
    [SerializeField] private float overrideRange = 3f;

    [Header("Override Duration Visual")]
    [SerializeField] Image image;

    [Header("Stun States")]
    public bool isStunned;

    [SerializeField] private CinemachineCamera cinemachineCamera;

    PlayerInputHandler playerInput;
    PlayerMovement playerMovement;

    [Header("Companion Target System")]
    [SerializeField] private Transform companionTargetEnemy;
    [SerializeField] private float companionScanRadius = 15f;

    [Header("Activation")]
    public static bool isActive = true;
    private bool isBeingPulled;

    #endregion

    void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (navAgent == null) navAgent = GetComponent<NavMeshAgent>();

        canvas = GetComponentInChildren<Canvas>();
        if (canvas != null)
        {
            canvas.worldCamera = Camera.main;
        }

        animator = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody>();
        puzzleRandomizer = GetComponentInChildren<PuzzleRandomizer>();

        if (overridePanelUI != null) overridePanelUI.SetActive(false);
        if (image != null) image.gameObject.SetActive(false);

        if (navAgent != null) navAgent.stoppingDistance = attackRange;
    }

    void Start()
    {
        playerInput = FindAnyObjectByType<PlayerInputHandler>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();

        if (puzzleRandomizer != null)
        {
            puzzle = puzzleRandomizer.PickRandomPuzzle();
            if (puzzle != null)
            {
                puzzle.SetActive(true);
                overrideProblemUI = puzzle.transform.GetChild(0).gameObject;
                overrideSolutionUI = puzzle.transform.GetChild(1).gameObject;
            }
        }

        puzzleValidator = GetComponentInChildren<PuzzleValidator>();

        if (overrideProblemUI != null) overrideProblemUI.SetActive(false);
        if (overrideSolutionUI != null) overrideSolutionUI.SetActive(false);

        uniqueAngle = (Random.Range(0,5)) *  45f;
    }

    void Update()
    {
        if (!isActive) return;
        if (enemyHealth.isDead) return;
        if (isBeingPulled) return;
        if (isStunned) return;

        if (enemyHealth.isHazed && playerInput != null && playerInput.InteractTap)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= overrideRange)
            {
                Vector3 directionToEnemy = (transform.position - playerTransform.position).normalized;
                float angle = Vector3.Angle(playerTransform.forward, directionToEnemy);

                if (angle <= overrideAngle)
                {
                    if (playerInput.IsTypingInTextBox() || playerMovement.isInPuzzle) return;
                    ShowOverrideProblem();
                    playerMovement.isInPuzzle = true;
                }
            }
        }

        if (overridePanelUI != null)
        {
            if (playerInput.IsTypingInTextBox() || playerMovement.isInPuzzle) return;
            overridePanelUI.SetActive(enemyHealth.isHazed && !isOverridden && !wantToOverride);
        }

        if (enemyHealth.isHazed && !isOverridden)
        {
            if (navAgent.enabled) navAgent.ResetPath();
            return;
        }

        if (isOverridden)
        {
            PerformCompanionBehavior();
        }
        else
        {
            DetectPlayer();
            UpdateBehaviorState();
        }
    }

    public void ShowOverrideProblem()
    {
        if (playerInput.IsTypingInTextBox() || playerMovement.isInPuzzle) return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("Camera Transfer");
        if (cinemachineCamera != null) cinemachineCamera.Priority = 5;

        Time.timeScale = 0f;
        if (overridePanelUI != null) overridePanelUI.SetActive(false);
        if (overrideProblemUI != null) overrideProblemUI.SetActive(true);

        playerMovement.SetMovementState(false);
        playerInput.blockGameplayUIInput = true;
        playerInput.ClearUITaps();
    }

    IEnumerator ShowOverrideProblemRoutine()
    {
        yield return new WaitForSeconds(2f);
        if (overrideProblemUI != null) overrideProblemUI.SetActive(false);
    }

    public void OverrideForDuration(float duration)
    {
        StopAllCoroutines();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (overrideSolutionUI != null) overrideSolutionUI.SetActive(false);
        Time.timeScale = 1f;
        if (cinemachineCamera != null) cinemachineCamera.Priority = 0;
        playerMovement.SetMovementState(true);

        StartCoroutine(OverrideRoutine(duration));
    }

    public void StartSolutionUI(bool wantToOverride)
    {
        if (overrideSolutionUI != null)
        {
            if (wantToOverride)
            {
                if (cinemachineCamera != null) cinemachineCamera.Priority = 3;
                Debug.Log("Player chose to override. Starting override routine.");

                overrideSolutionUI.SetActive(true);
                if (puzzleValidator != null) puzzleValidator.RetrieveActiveInputs(overrideSolutionUI);
            }
            else
            {
                StartCoroutine(ShowOverrideProblemRoutine());
            }
        }
    }

    public void Continue()
    {
        wantToOverride = true;
        if (overrideProblemUI != null) overrideProblemUI.SetActive(false);
        StartSolutionUI(wantToOverride);
    }

    public void Cancel()
    {
        Cursor.lockState = CursorLockMode.Locked;
        wantToOverride = false;
        if (cinemachineCamera != null) cinemachineCamera.Priority = 0;
        Time.timeScale = 1f;
        playerMovement.SetMovementState(true);
        if (overrideProblemUI != null) overrideProblemUI.SetActive(false);
    }

    IEnumerator OverrideRoutine(float duration)
    {
        isOverridden = true;
        if (image != null) image.gameObject.SetActive(true);

        enemyHealth.CancelHazeForOverride();

        isPlayerVisible = false;
        isPlayerInRange = false;

        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);

        float durationTime = duration;
        while (durationTime > 0)
        {
            durationTime -= Time.deltaTime;
            if (image != null) image.fillAmount = durationTime / duration;
            yield return null;
        }

        isOverridden = false;
        enemyHealth.Die();
    }

    public void HidePanel()
    {
        if (overridePanelUI != null) overridePanelUI.SetActive(false);
    }

    void PerformCompanionBehavior()
    {
        if (playerTransform == null) return;

        FindClosestEnemy();

        if (companionTargetEnemy != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, companionTargetEnemy.position);

            if (distanceToTarget > engagementRange)
            {
                animator.SetBool("Walk", false);
                animator.SetBool("Run", true);
                if (navAgent.enabled) navAgent.SetDestination(companionTargetEnemy.position);
            }
            else
            {
                animator.SetBool("Walk", false);
                animator.SetBool("Run", false);
                if (navAgent.enabled) navAgent.ResetPath();

                transform.LookAt(new Vector3(companionTargetEnemy.position.x, transform.position.y, companionTargetEnemy.position.z));

                if (!isOnAttackCooldown)
                {
                    animator.SetTrigger("Attack" + Random.Range(1, 3));
                    EnemyHealth targetHealth = companionTargetEnemy.GetComponent<EnemyHealth>();

                    if (targetHealth != null)
                    {
                        targetHealth.TakeDamage(damage);
                    }

                    StartCoroutine(AttackCooldownRoutine());
                }
            }
        }
        else
        {
            float followDistance = 2.5f;
            Vector3 targetPosition = playerTransform.position - playerTransform.forward * followDistance;
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer > followDistance + 1f)
            {
                animator.SetBool("Run", false);
                animator.SetBool("Walk", true);
                if (navAgent.enabled) navAgent.SetDestination(targetPosition);
            }
            else
            {
                animator.SetBool("Walk", false);
                animator.SetBool("Run", false);
                if (navAgent.enabled) navAgent.ResetPath();
            }
        }
    }

    void FindClosestEnemy()
    {
        Collider[] nearbyEnemies = Physics.OverlapSphere(transform.position, companionScanRadius, enemyLayerMask);
        float closestDistance = Mathf.Infinity;
        Transform bestTarget = null;

        foreach (Collider col in nearbyEnemies)
        {
            if (col.gameObject == this.gameObject || col.transform.root == this.transform)
                continue;

            EnemyHealth targetHealth = col.GetComponentInParent<EnemyHealth>();
            if (targetHealth == null || targetHealth.isDead || targetHealth.isHazed)
                continue;

            EnemyAI targetAI = col.GetComponentInParent<EnemyAI>();
            if (targetAI != null && targetAI.isOverridden)
                continue;

            float distance = Vector3.Distance(transform.position, targetHealth.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestTarget = targetHealth.transform;
            }
        }

        companionTargetEnemy = bestTarget;
    }

    void UpdateBehaviorState()
    {
        if (!isPlayerVisible && !isPlayerInRange)
        {
            PerformPatrol();
        }
        else if (isPlayerVisible && !isPlayerInRange)
        {
            PerformChase();
        }
        else if (isPlayerVisible && isPlayerInRange)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer > attackRange)
            {
                // Fix: Force units to keep dynamic ring targets when within engagement bounds
                PerformChase();
            }
            else
            {
                PerformAttack();
            }
        }
    }

    void DetectPlayer()
    {
        isPlayerVisible = Physics.CheckSphere(transform.position, visionRange, playerLayerMask);
        isPlayerInRange = Physics.CheckSphere(transform.position, engagementRange, playerLayerMask);
    }

    void FindPatrolPoint()
    {
        float randomX = Random.Range(-patrolRadius, patrolRadius);
        float randomZ = Random.Range(-patrolRadius, patrolRadius);

        Vector3 potentialPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(potentialPoint, -transform.up, 2f, terrainLayer))
        {
            currentPatrolPoint = potentialPoint;
            hasPatrolPoint = true;
        }
    }

    void PerformPatrol()
    {
        if (!hasPatrolPoint)
        {
            animator.SetBool("Run", false);
            animator.SetBool("Walk", true);
            FindPatrolPoint();
        }

        if (hasPatrolPoint && navAgent.enabled)
        {
            navAgent.SetDestination(currentPatrolPoint);
            animator.SetBool("Walk", true);
        }

        if (Vector3.Distance(transform.position, currentPatrolPoint) < 1f)
        {
            hasPatrolPoint = false;
            if (navAgent.enabled) navAgent.ResetPath();
            animator.SetBool("Walk", false);
            animator.SetBool("Run", false);
        }
    }

    void PerformChase()
    {
        if (playerTransform != null)
        {
            animator.SetBool("Walk", false);
            animator.SetBool("Run", true);

            // Fix: Reset avoidance priority back to baseline while actively moving
            if (navAgent.enabled)
            {
                navAgent.avoidancePriority = 50;
            }

            // uniqueAngle = (gameObject.GetInstanceID() % 8) * 45f;
            Vector3 offset = Quaternion.Euler(0, uniqueAngle, 0) * Vector3.forward * (attackRange * 0.9f);
            Vector3 targetPosition = playerTransform.position + offset;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(targetPosition, out hit, 2f, NavMesh.AllAreas))
            {
                if (navAgent.enabled) navAgent.SetDestination(hit.position);
            }
            else
            {
                if (navAgent.enabled) navAgent.SetDestination(playerTransform.position);
            }
        }
    }

    void PerformAttack()
    {
        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);

        if (navAgent.enabled && navAgent.hasPath)
        {
            navAgent.ResetPath();
        }

        // Fix: Boost priority state so running units actively dynamic-route around this combat attacker
        if (navAgent.enabled)
        {
            navAgent.avoidancePriority = 40;
        }

        if (playerTransform != null)
        {
            transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
        }

        if (!isOnAttackCooldown)
        {
            animator.SetTrigger("Attack" + Random.Range(1, 3));
            if (attackType == (int)EnemyType.enemyType.Range)
            {
                Shoot();
            }
            StartCoroutine(AttackCooldownRoutine());
        }
    }

    IEnumerator AttackCooldownRoutine()
    {
        isOnAttackCooldown = true;
        yield return new WaitForSeconds(attackCooldown);
        isOnAttackCooldown = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, engagementRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, companionScanRadius);
    }

    void Shoot()
    {
        if (bulletPrefab != null && bulletLocation != null)
        {
            Instantiate(bulletPrefab, bulletLocation.position, bulletLocation.rotation);
        }
    }

    void ActivateEnemy()
    {
        isActive = true;
    }

    public void ApplyPull(Vector3 targetPosition, float force, float duration = 0.3f)
    {
        StartCoroutine(PullRoutine(targetPosition, force, duration));
    }

    private IEnumerator PullRoutine(Vector3 targetPosition, float force, float duration)
    {
        if (enemyHealth.isDead || isOverridden)
            yield break;

        PrepareForPhysicsLaunch();

        Vector3 direction = (targetPosition - transform.position).normalized;
        rb.AddForce(direction * force, ForceMode.Impulse);

        yield return new WaitForSeconds(duration);

        CompletePhysicsLaunch();
    }

    public void PrepareForPhysicsLaunch()
    {
        if (enemyHealth.isDead) return;

        isBeingPulled = true;
        navAgent.enabled = false;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
    }

    public void CompletePhysicsLaunch()
    {
        if (enemyHealth.isDead) return;

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        navAgent.enabled = true;
        navAgent.Warp(transform.position);

        isBeingPulled = false;
    }

    public void Stun(float duration)
    {
        if (enemyHealth.isDead) return;
        StartCoroutine(StunRoutine(duration));
    }

    private IEnumerator StunRoutine(float duration)
    {
        isStunned = true;

        if (navAgent.enabled)
        {
            navAgent.ResetPath();
        }

        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);

        yield return new WaitForSeconds(duration);

        isStunned = false;
    }
}
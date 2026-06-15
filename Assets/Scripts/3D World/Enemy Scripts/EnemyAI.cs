using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using Unity.Cinemachine;

public class EnemyAI : MonoBehaviour
{
    #region Variable Declarations

    [Header("References")]
    public Transform playerTransform;
    public NavMeshAgent navAgent;
    public Animator animator;
    EnemyHealth enemyHealth;
    protected Rigidbody rb;
    PuzzleValidator puzzleValidator;
    PuzzleRandomizer puzzleRandomizer;

    [Header("Layers")]
    [SerializeField] LayerMask terrainLayer;
    [SerializeField] LayerMask playerLayerMask;
    [SerializeField] LayerMask enemyLayerMask;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolRadius = 10f;
    [SerializeField] private float patrolStoppingDistance = 0.2f;
    [SerializeField] private float patrolPointReachDistance = 0.6f;
    [SerializeField] private float patrolWaitTime = 1f;
    [SerializeField] private int patrolSampleAttempts = 12;
    [SerializeField] private float patrolSampleDistance = 3f;

    private Vector3 spawnPosition;
    private Vector3 currentPatrolPoint;
    private bool hasPatrolPoint;
    private float patrolWaitTimer;
    private NavMeshPath patrolPath;

    [Header("Combat Settings")]
    public float attackCooldown = 1f;
    public bool isOnAttackCooldown;
    public float damage;
    public float attackRange = 1.8f;
    public float stopDistance = 2.2f;
    public int attackType; // 0 for Melee, 1 for Ranged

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
    private float overrideChance = 100f;
    private bool canBeOverriden;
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
    private float uniqueAngle;

    #endregion

    protected virtual void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();

        spawnPosition = transform.position;
        patrolPath = new NavMeshPath();

        if (navAgent != null)
        {
            navAgent.stoppingDistance = patrolStoppingDistance;
            navAgent.autoBraking = true;
        }

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        uniqueAngle = Random.Range(0, 8) * 45f;

        canvas = GetComponentInChildren<Canvas>();

        if (canvas != null)
        {
            canvas.worldCamera = Camera.main;
        }

        animator = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody>();
        puzzleRandomizer = GetComponentInChildren<PuzzleRandomizer>();

        if (overridePanelUI != null)
        {
            overridePanelUI.SetActive(false);
        }

        if (image != null)
        {
            image.gameObject.SetActive(false);
        }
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

        uniqueAngle = (Random.Range(0, 5)) * 45f;

        canBeOverriden = Random.Range(0, 100) <= overrideChance;
    }

    void Update()
    {
        if (!isActive) return;
        if (enemyHealth.isDead) return;
        if (isBeingPulled) return;
        if (isStunned) return;

        if (enemyHealth.isHazed && !canBeOverriden)
        {
            enemyHealth.Die();
            return;
        }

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


        Cursor.visible = true;

        if (cinemachineCamera != null) cinemachineCamera.Priority = 5;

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

        Cursor.visible = false;
        if (overrideSolutionUI != null) overrideSolutionUI.SetActive(false);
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

        wantToOverride = false;
        if (cinemachineCamera != null) cinemachineCamera.Priority = 0;
        playerMovement.SetMovementState(true);
        if (overrideProblemUI != null) overrideProblemUI.SetActive(false);
        playerMovement.isInPuzzle = false;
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
        if (playerTransform == null)
        {
            isPlayerVisible = false;
            isPlayerInRange = false;
            return;
        }

        float sqrDistance = (playerTransform.position - transform.position).sqrMagnitude;

        isPlayerVisible = sqrDistance <= visionRange * visionRange;
        isPlayerInRange = sqrDistance <= engagementRange * engagementRange;
    }

    bool FindPatrolPoint()
    {
        if (navAgent == null || !navAgent.enabled || !navAgent.isOnNavMesh)
            return false;

        for (int i = 0; i < patrolSampleAttempts; i++)
        {
            Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
            randomDirection.y = 0f;

            Vector3 randomPoint = spawnPosition + randomDirection;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, patrolSampleDistance, NavMesh.AllAreas))
            {
                if (navAgent.CalculatePath(hit.position, patrolPath) && patrolPath.status == NavMeshPathStatus.PathComplete)
                {
                    currentPatrolPoint = hit.position;
                    hasPatrolPoint = true;
                    return true;
                }
            }
        }

        hasPatrolPoint = false;
        return false;
    }

    void PerformPatrol()
    {
        if (navAgent == null || !navAgent.enabled || !navAgent.isOnNavMesh)
            return;

        navAgent.stoppingDistance = patrolStoppingDistance;
        navAgent.avoidancePriority = 60;

        animator.SetBool("Run", false);

        if (!hasPatrolPoint)
        {
            if (patrolWaitTimer > 0f)
            {
                patrolWaitTimer -= Time.deltaTime;
                animator.SetBool("Walk", false);
                return;
            }

            bool foundPoint = FindPatrolPoint();

            if (!foundPoint)
            {
                animator.SetBool("Walk", false);
                return;
            }

            navAgent.SetDestination(currentPatrolPoint);
            animator.SetBool("Walk", true);
            return;
        }

        if (navAgent.pathPending)
            return;

        bool reachedDestination =
            navAgent.remainingDistance <= navAgent.stoppingDistance + patrolPointReachDistance;

        bool hasInvalidPath =
            navAgent.pathStatus == NavMeshPathStatus.PathInvalid ||
            navAgent.pathStatus == NavMeshPathStatus.PathPartial;

        if (reachedDestination || hasInvalidPath)
        {
            hasPatrolPoint = false;
            patrolWaitTimer = patrolWaitTime;

            navAgent.ResetPath();

            animator.SetBool("Walk", false);
            animator.SetBool("Run", false);

            return;
        }

        animator.SetBool("Walk", navAgent.velocity.sqrMagnitude > 0.05f);
    }

    protected virtual void PerformChase()
    {
        if (playerTransform != null)
        {
            animator.SetBool("Walk", true);
            animator.SetBool("Run", true);

            if (navAgent.enabled && navAgent.isOnNavMesh)
            {
                navAgent.stoppingDistance = 0.1f;
                navAgent.avoidancePriority = 50;
            }

            Vector3 offset = Quaternion.Euler(0, uniqueAngle, 0) * Vector3.forward * (attackRange * 0.9f);
            Vector3 targetPosition = playerTransform.position + offset;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(targetPosition, out hit, 2f, NavMesh.AllAreas))
            {
                if (navAgent.enabled && navAgent.isOnNavMesh)
                {
                    navAgent.SetDestination(hit.position);
                }
            }
            else
            {
                if (navAgent.enabled && navAgent.isOnNavMesh)
                {
                    navAgent.SetDestination(playerTransform.position);
                }
            }
        }
    }

    protected virtual void PerformAttack()
    {
        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);

        if (navAgent.enabled && navAgent.isOnNavMesh)
        {
            navAgent.stoppingDistance = attackRange;
            navAgent.avoidancePriority = 40;

            if (navAgent.hasPath)
            {
                navAgent.ResetPath();
            }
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
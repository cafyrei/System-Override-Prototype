using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using Unity.Cinemachine;

public class EnemyAI : MonoBehaviour
{
    #region Variable Declarations
    // this is a comment for commit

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
    private float overrideChance = 40f;
    private bool canBeOverriden;
    GameObject puzzle;
    GameObject overrideProblemUI;
    GameObject overrideSolutionUI;
    private bool wantToOverride;
    private Canvas canvas;

    [Header("Override Interaction")]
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

    [Header("Performance Settings")]
    [SerializeField] private float detectionInterval = 0.2f;
    [SerializeField] private float pathUpdateInterval = 0.2f;
    [SerializeField] private float companionScanInterval = 0.35f;
    [SerializeField] private float destinationRepathThreshold = 0.5f;
    [SerializeField] private int maxCompanionScanColliders = 20;

    [Header("Activation")]
    public static bool isActive = true;

    private bool isBeingPulled;
    private float uniqueAngle;

    private float nextDetectionTime;
    private float nextPathUpdateTime;
    private float nextCompanionScanTime;

    private Vector3 lastDestination;
    private bool hasDestination;

    private bool overridePanelState;
    private bool hasResetPathFromHaze;

    private Collider[] enemyScanResults;

    private Coroutine overrideCoroutine;
    private Coroutine stunCoroutine;
    private Coroutine pullCoroutine;

    private bool currentWalkState;
    private bool currentRunState;
    private int currentAvoidancePriority = -1;

    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int RunHash = Animator.StringToHash("Run");
    private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
    private static readonly int Attack2Hash = Animator.StringToHash("Attack2");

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

                if (puzzle.transform.childCount >= 2)
                {
                    overrideProblemUI = puzzle.transform.GetChild(0).gameObject;
                    overrideSolutionUI = puzzle.transform.GetChild(1).gameObject;
                }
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
        if (enemyHealth == null) return;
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
            if (IsPlayerTypingOrInPuzzle()) return;

            bool shouldShowPanel = enemyHealth.isHazed && !isOverridden && !wantToOverride;
            SetOverridePanel(shouldShowPanel);
        }

        if (enemyHealth.isHazed && !isOverridden)
        {
            if (!hasResetPathFromHaze)
            {
                SafeResetPath();
                hasResetPathFromHaze = true;
            }

            return;
        }

        hasResetPathFromHaze = false;

        if (isOverridden)
        {
            PerformCompanionBehavior();
        }
        else
        {
            if (Time.time >= nextDetectionTime)
            {
                nextDetectionTime = Time.time + Mathf.Max(0.01f, detectionInterval);
                DetectPlayer();
            }

            UpdateBehaviorState();
        }
    }

    private void HandleOverrideInteraction()
    {
        if (playerTransform == null) return;
        if (playerInput == null) return;
        if (playerMovement == null) return;
        if (!enemyHealth.isHazed) return;
        if (!playerInput.InteractTap) return;

        float overrideRangeSqr = overrideRange * overrideRange;
        float distanceSqr = (transform.position - playerTransform.position).sqrMagnitude;

        if (distanceSqr > overrideRangeSqr) return;

        Vector3 directionToEnemy = (transform.position - playerTransform.position).normalized;
        float angle = Vector3.Angle(playerTransform.forward, directionToEnemy);

        if (angle > overrideAngle) return;
        if (IsPlayerTypingOrInPuzzle()) return;

        ShowOverrideProblem();
    }

    private bool IsPlayerTypingOrInPuzzle()
    {
        bool isTyping = playerInput != null && playerInput.IsTypingInTextBox();
        bool isInPuzzle = playerMovement != null && playerMovement.isInPuzzle;

        return isTyping || isInPuzzle;
    }

    private void SetOverridePanel(bool state)
    {
        if (overridePanelUI == null) return;
        if (overridePanelState == state) return;

        overridePanelState = state;
        overridePanelUI.SetActive(state);
    }

    public void ShowOverrideProblem()
    {
        if (playerInput.IsTypingInTextBox() || playerMovement.isInPuzzle) return;


        Cursor.visible = true;

        if (cinemachineCamera != null) cinemachineCamera.Priority = 5;

        if (overridePanelUI != null) overridePanelUI.SetActive(false);
        if (overrideProblemUI != null) overrideProblemUI.SetActive(true);

        playerMovement.SetMovementState(false, 0f);
        playerMovement.isInPuzzle = true;

        playerInput.blockGameplayUIInput = true;
        playerInput.ClearUITaps();
    }

    IEnumerator ShowOverrideProblemRoutine()
    {
        yield return new WaitForSeconds(2f);

        if (overrideProblemUI != null)
        {
            overrideProblemUI.SetActive(false);
        }
    }

    public void OverrideForDuration(float duration)
    {
        if (overrideCoroutine != null)
        {
            StopCoroutine(overrideCoroutine);
        }

        Cursor.visible = false;

        if (overrideSolutionUI != null)
        {
            overrideSolutionUI.SetActive(false);
        }

        if (cinemachineCamera != null)
        {
            cinemachineCamera.Priority = 0;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementState(true);
            playerMovement.isInPuzzle = false;
        }

        if (playerInput != null)
        {
            playerInput.blockGameplayUIInput = false;
            playerInput.ClearUITaps();
        }

        overrideCoroutine = StartCoroutine(OverrideRoutine(duration));
    }

    public void StartSolutionUI(bool shouldOverride)
    {
        if (overrideSolutionUI == null) return;

        if (shouldOverride)
        {
            if (cinemachineCamera != null)
            {
                cinemachineCamera.Priority = 3;
            }

            Debug.Log("Player chose to override. Starting override routine.");

            overrideSolutionUI.SetActive(true);

            if (puzzleValidator != null)
            {
                puzzleValidator.RetrieveActiveInputs(overrideSolutionUI);
            }
        }
        else
        {
            StartCoroutine(ShowOverrideProblemRoutine());
        }
    }

    public void Continue()
    {
        wantToOverride = true;

        if (overrideProblemUI != null)
        {
            overrideProblemUI.SetActive(false);
        }

        StartSolutionUI(wantToOverride);
    }

    public void Cancel()
    {
        wantToOverride = false;

        if (cinemachineCamera != null)
        {
            cinemachineCamera.Priority = 0;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementState(true);
            playerMovement.isInPuzzle = false;
        }

        if (playerInput != null)
        {
            playerInput.blockGameplayUIInput = false;
            playerInput.ClearUITaps();
        }

        if (overrideProblemUI != null)
        {
            overrideProblemUI.SetActive(false);
        }
    }

    IEnumerator OverrideRoutine(float duration)
    {
        isOverridden = true;

        if (image != null)
        {
            image.gameObject.SetActive(true);
        }

        if (enemyHealth != null)
        {
            enemyHealth.CancelHazeForOverride();
        }

        isPlayerVisible = false;
        isPlayerInRange = false;

        SetMovementAnimation(false, false);

        float durationTime = duration;

        while (durationTime > 0f)
        {
            durationTime -= Time.deltaTime;

            if (image != null)
            {
                image.fillAmount = durationTime / duration;
            }

            yield return null;
        }

        isOverridden = false;

        if (image != null)
        {
            image.gameObject.SetActive(false);
        }

        if (enemyHealth != null)
        {
            enemyHealth.Die();
        }

        overrideCoroutine = null;
    }

    public void HidePanel()
    {
        SetOverridePanel(false);
    }

    void PerformCompanionBehavior()
    {
        if (playerTransform == null) return;

        if (Time.time >= nextCompanionScanTime)
        {
            nextCompanionScanTime = Time.time + Mathf.Max(0.01f, companionScanInterval);
            FindClosestEnemy();
        }

        if (companionTargetEnemy != null)
        {
            float distanceToTargetSqr = (transform.position - companionTargetEnemy.position).sqrMagnitude;
            float engagementRangeSqr = engagementRange * engagementRange;

            if (distanceToTargetSqr > engagementRangeSqr)
            {
                SetMovementAnimation(false, true);
                TrySetDestination(companionTargetEnemy.position);
            }
            else
            {
                SetMovementAnimation(false, false);
                SafeResetPath();

                transform.LookAt(new Vector3(
                    companionTargetEnemy.position.x,
                    transform.position.y,
                    companionTargetEnemy.position.z
                ));

                if (!isOnAttackCooldown)
                {
                    TriggerRandomAttack();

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

            float distanceToPlayerSqr = (transform.position - playerTransform.position).sqrMagnitude;
            float followLimit = followDistance + 1f;
            float followLimitSqr = followLimit * followLimit;

            if (distanceToPlayerSqr > followLimitSqr)
            {
                SetMovementAnimation(true, false);
                TrySetDestination(targetPosition);
            }
            else
            {
                SetMovementAnimation(false, false);
                SafeResetPath();
            }
        }
    }

    void FindClosestEnemy()
    {
        if (enemyScanResults == null || enemyScanResults.Length == 0)
        {
            enemyScanResults = new Collider[Mathf.Max(1, maxCompanionScanColliders)];
        }

        int count = Physics.OverlapSphereNonAlloc(
            transform.position,
            companionScanRadius,
            enemyScanResults,
            enemyLayerMask
        );

        float closestDistanceSqr = Mathf.Infinity;
        Transform bestTarget = null;

        for (int i = 0; i < count; i++)
        {
            Collider col = enemyScanResults[i];
            if (col == null) continue;

            EnemyHealth targetHealth = col.GetComponentInParent<EnemyHealth>();

            if (targetHealth == null) continue;
            if (targetHealth == enemyHealth) continue;
            if (targetHealth.isDead) continue;
            if (targetHealth.isHazed) continue;

            EnemyAI targetAI = targetHealth.GetComponent<EnemyAI>();

            if (targetAI != null && targetAI.isOverridden) continue;

            float distanceSqr = (transform.position - targetHealth.transform.position).sqrMagnitude;

            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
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
            if (playerTransform == null) return;

            float distanceToPlayerSqr = (transform.position - playerTransform.position).sqrMagnitude;
            float attackRangeSqr = attackRange * attackRange;

            if (distanceToPlayerSqr > attackRangeSqr)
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
            transform.LookAt(new Vector3(
                playerTransform.position.x,
                transform.position.y,
                playerTransform.position.z
            ));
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

    private void TrySetDestination(Vector3 destination, bool force = false)
    {
        if (navAgent == null) return;
        if (!navAgent.enabled) return;

        if (!force)
        {
            if (Time.time < nextPathUpdateTime) return;

            float repathThresholdSqr = destinationRepathThreshold * destinationRepathThreshold;

            if (hasDestination && (lastDestination - destination).sqrMagnitude < repathThresholdSqr)
            {
                return;
            }
        }

        navAgent.SetDestination(destination);

        lastDestination = destination;
        hasDestination = true;

        nextPathUpdateTime = Time.time + Mathf.Max(0.01f, pathUpdateInterval);
    }

    private void SafeResetPath()
    {
        if (navAgent != null && navAgent.enabled && navAgent.hasPath)
        {
            navAgent.ResetPath();
        }

        hasDestination = false;
    }

    private void SetMovementAnimation(bool walk, bool run)
    {
        if (animator == null) return;

        if (currentWalkState != walk)
        {
            currentWalkState = walk;
            animator.SetBool(WalkHash, walk);
        }

        if (currentRunState != run)
        {
            currentRunState = run;
            animator.SetBool(RunHash, run);
        }
    }

    private void TriggerRandomAttack()
    {
        if (animator == null) return;

        int attackHash = Random.Range(0, 2) == 0 ? Attack1Hash : Attack2Hash;
        animator.SetTrigger(attackHash);
    }

    private void SetAvoidancePriority(int priority)
    {
        if (navAgent == null) return;
        if (!navAgent.enabled) return;
        if (currentAvoidancePriority == priority) return;

        currentAvoidancePriority = priority;
        navAgent.avoidancePriority = priority;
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
            SoundManager.PlaySound(SoundType.AYLIT_SHOOT);
            Instantiate(bulletPrefab, bulletLocation.position, bulletLocation.rotation);
        }
    }

    void ActivateEnemy()
    {
        isActive = true;
    }

    public void ApplyPull(Vector3 targetPosition, float force, float duration = 0.3f)
    {
        if (pullCoroutine != null)
        {
            StopCoroutine(pullCoroutine);
        }

        pullCoroutine = StartCoroutine(PullRoutine(targetPosition, force, duration));
    }

    private IEnumerator PullRoutine(Vector3 targetPosition, float force, float duration)
    {
        if (enemyHealth == null) yield break;
        if (enemyHealth.isDead || isOverridden) yield break;
        if (rb == null) yield break;
        if (navAgent == null) yield break;

        PrepareForPhysicsLaunch();

        Vector3 direction = (targetPosition - transform.position).normalized;
        rb.AddForce(direction * force, ForceMode.Impulse);

        yield return new WaitForSeconds(duration);

        CompletePhysicsLaunch();

        pullCoroutine = null;
    }

    public void PrepareForPhysicsLaunch()
    {
        if (enemyHealth == null) return;
        if (enemyHealth.isDead) return;
        if (rb == null) return;
        if (navAgent == null) return;

        isBeingPulled = true;

        navAgent.enabled = false;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
    }

    public void CompletePhysicsLaunch()
    {
        if (enemyHealth == null) return;
        if (enemyHealth.isDead) return;
        if (rb == null) return;
        if (navAgent == null) return;

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        navAgent.enabled = true;
        navAgent.Warp(transform.position);

        isBeingPulled = false;
    }

    public void Stun(float duration)
    {
        if (enemyHealth == null) return;
        if (enemyHealth.isDead) return;

        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
        }

        stunCoroutine = StartCoroutine(StunRoutine(duration));
    }

    private IEnumerator StunRoutine(float duration)
    {
        isStunned = true;

        SafeResetPath();
        SetMovementAnimation(false, false);

        yield return new WaitForSeconds(duration);

        isStunned = false;
        stunCoroutine = null;
    }
}
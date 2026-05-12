using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyStealthAI : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitTime = 2f;

    [Header("Detection")]
    public Transform player;
    public Transform eyePoint;

    public float detectionRange = 6f;
    public float viewAngle = 90f;

    [Tooltip("Include Player + Walls layers")]
    public LayerMask visionMask;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    [Header("Search")]
    public float searchDuration = 3f;

    private NavMeshAgent agent;

    private int currentPatrolIndex = 0;
    private bool isWaiting = false;

    private Vector2 lastKnownPlayerPosition;

    private float searchTimer = 0f;

    private enum AIState
    {
        Patrol,
        Chase,
        Search
    }

    private AIState currentState = AIState.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // IMPORTANT FOR 2D
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = patrolSpeed;

        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (player == null) return;

        UpdateFacingDirection();

        switch (currentState)
        {
            case AIState.Patrol:
                PatrolUpdate();
                break;

            case AIState.Chase:
                ChaseUpdate();
                break;

            case AIState.Search:
                SearchUpdate();
                break;
        }
    }

    // =========================
    // PATROL
    // =========================
    void PatrolUpdate()
    {
        agent.speed = patrolSpeed;

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!isWaiting)
            {
                StartCoroutine(WaitAtPatrolPoint());
            }
        }
    }

    IEnumerator WaitAtPatrolPoint()
    {
        isWaiting = true;

        yield return new WaitForSeconds(waitTime);

        GoToNextPatrolPoint();

        isWaiting = false;
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        agent.SetDestination(
            patrolPoints[currentPatrolIndex].position
        );

        currentPatrolIndex =
            (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    // =========================
    // CHASE
    // =========================
    void ChaseUpdate()
    {
        agent.speed = chaseSpeed;

        if (CanSeePlayer())
        {
            lastKnownPlayerPosition = player.position;

            agent.SetDestination(lastKnownPlayerPosition);

            searchTimer = 0f;
        }
        else
        {
            searchTimer += Time.deltaTime;

            if (searchTimer >= 1f)
            {
                StartSearch();
            }
        }
    }

    void StartChase()
    {
        currentState = AIState.Chase;

        lastKnownPlayerPosition = player.position;

        agent.SetDestination(lastKnownPlayerPosition);
    }

    // =========================
    // SEARCH
    // =========================
    void SearchUpdate()
    {
        agent.speed = patrolSpeed;

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        agent.SetDestination(lastKnownPlayerPosition);

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            searchTimer += Time.deltaTime;

            if (searchTimer >= searchDuration)
            {
                ReturnToPatrol();
            }
        }
    }

    void StartSearch()
    {
        currentState = AIState.Search;

        searchTimer = 0f;

        agent.SetDestination(lastKnownPlayerPosition);
    }

    void ReturnToPatrol()
    {
        currentState = AIState.Patrol;

        GoToNextPatrolPoint();
    }

    // =========================
    // DETECTION
    // =========================
    bool CanSeePlayer()
    {
        Vector2 directionToPlayer =
            (player.position - eyePoint.position).normalized;

        // RANGE CHECK
        if (Vector2.Distance(
            eyePoint.position,
            player.position) > detectionRange)
        {
            return false;
        }

        // ANGLE CHECK
        float angle =
            Vector2.Angle(transform.right, directionToPlayer);

        if (angle > viewAngle / 2f)
        {
            return false;
        }

        // WALL CHECK
        RaycastHit2D hit = Physics2D.Raycast(
            eyePoint.position,
            directionToPlayer,
            detectionRange,
            visionMask
        );

        if (hit.collider != null)
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    // =========================
    // FACING DIRECTION
    // =========================
    void UpdateFacingDirection()
    {
        Vector2 velocity = agent.velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.right = velocity.normalized;
        }
    }

    // =========================
    // GIZMOS
    // =========================
    void OnDrawGizmosSelected()
    {
        if (eyePoint == null) return;

        // Detection Radius
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            eyePoint.position,
            detectionRange
        );

        // Left FOV Boundary
        Vector3 leftBoundary =
            Quaternion.Euler(0, 0, -viewAngle / 2)
            * transform.right;

        // Right FOV Boundary
        Vector3 rightBoundary =
            Quaternion.Euler(0, 0, viewAngle / 2)
            * transform.right;

        // Draw FOV
        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
            eyePoint.position,
            leftBoundary * detectionRange
        );

        Gizmos.DrawRay(
            eyePoint.position,
            rightBoundary * detectionRange
        );

        // Forward Direction
        Gizmos.color = Color.blue;

        Gizmos.DrawRay(
            eyePoint.position,
            transform.right * detectionRange
        );
    }
}
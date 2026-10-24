using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyStealthAI : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float waitTime = 2f;
    [SerializeField] private float patrolPointSampleRadius = 1.5f;
    [SerializeField] private float reachedDistancePadding = 0.2f;

    [Header("Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform eyePoint;

    public float detectionRange = 6f;
    public float viewAngle = 90f;

    [Tooltip("Include Player + Walls layers")]
    [SerializeField] private LayerMask visionMask;

    [Header("Vision Cone Visual")]
    [SerializeField] private bool showVisionCone = true;

    [SerializeField] private MeshFilter visionConeMeshFilter;
    [SerializeField] private MeshRenderer visionConeRenderer;

    [SerializeField] private Material visionConeMaterial;

    [SerializeField, Range(8, 64)] private int coneSegments = 24;

    [Tooltip("Use only Wall/Obstacle layers here. Do NOT include Player.")]
    [SerializeField] private LayerMask coneObstacleMask;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float agentStoppingDistance = 0.1f;

    [Header("Search")]
    [SerializeField] private float searchDuration = 3f;
    [SerializeField] private float loseSightDelay = 1f;

    private NavMeshAgent agent;

    private int currentPatrolIndex = 0;
    private bool isWaiting = false;
    private Coroutine waitRoutine;

    private Vector3 lastKnownPlayerPosition;
    private float searchTimer = 0f;

    private Mesh visionConeMesh;
    private Vector3[] coneVertices;
    private int[] coneTriangles;
    private Color[] coneColors;

    private enum AIState
    {
        Patrol,
        Chase,
        Search
    }

    private AIState currentState = AIState.Patrol;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError($"{gameObject.name} has no NavMeshAgent.");
            enabled = false;
            return;
        }

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = patrolSpeed;
        agent.stoppingDistance = agentStoppingDistance;
        agent.autoBraking = true;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        TryGoToNextPatrolPoint();

        SetupVisionCone();
    }

    private void Update()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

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

    private void PatrolUpdate()
    {
        agent.speed = patrolSpeed;

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (agent.pathPending)
            return;

        if (!agent.hasPath && !isWaiting)
        {
            TryGoToNextPatrolPoint();
            return;
        }

        bool pathFailed =
            agent.pathStatus == NavMeshPathStatus.PathInvalid ||
            agent.pathStatus == NavMeshPathStatus.PathPartial;

        if (pathFailed)
        {
            Debug.LogWarning($"{gameObject.name} has invalid patrol path. Trying next patrol point.");
            TryGoToNextPatrolPoint();
            return;
        }

        bool reachedDestination =
            agent.remainingDistance <= agent.stoppingDistance + reachedDistancePadding;

        if (reachedDestination && !isWaiting)
        {
            waitRoutine = StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        isWaiting = true;

        yield return new WaitForSeconds(waitTime);

        if (currentState == AIState.Patrol)
        {
            TryGoToNextPatrolPoint();
        }

        isWaiting = false;
        waitRoutine = null;
    }

    private bool TryGoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogWarning($"{gameObject.name} has no patrol points assigned.");
            return false;
        }

        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return false;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            Transform patrolPoint = patrolPoints[currentPatrolIndex];

            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;

            if (patrolPoint == null)
            {
                Debug.LogWarning($"{gameObject.name} has a missing patrol point.");
                continue;
            }

            if (NavMesh.SamplePosition(patrolPoint.position, out NavMeshHit hit, patrolPointSampleRadius, NavMesh.AllAreas))
            {
                bool destinationSet = agent.SetDestination(hit.position);

                if (destinationSet)
                {
                    return true;
                }
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} patrol point '{patrolPoint.name}' is not near the NavMesh.");
            }
        }

        Debug.LogWarning($"{gameObject.name} could not find a valid patrol destination.");
        return false;
    }

    // =========================
    // CHASE
    // =========================

    private void ChaseUpdate()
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

            if (searchTimer >= loseSightDelay)
            {
                StartSearch();
            }
        }
    }

    private void StartChase()
    {
        StopWaiting();

        currentState = AIState.Chase;

        searchTimer = 0f;
        lastKnownPlayerPosition = player.position;

        agent.speed = chaseSpeed;
        agent.SetDestination(lastKnownPlayerPosition);
    }

    // =========================
    // SEARCH
    // =========================

    private void SearchUpdate()
    {
        agent.speed = patrolSpeed;

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (!agent.pathPending && agent.hasPath)
        {
            bool reachedLastKnownPosition =
                agent.remainingDistance <= agent.stoppingDistance + reachedDistancePadding;

            if (reachedLastKnownPosition)
            {
                searchTimer += Time.deltaTime;

                if (searchTimer >= searchDuration)
                {
                    ReturnToPatrol();
                }
            }
        }
    }

    private void StartSearch()
    {
        StopWaiting();

        currentState = AIState.Search;

        searchTimer = 0f;

        agent.speed = patrolSpeed;
        agent.SetDestination(lastKnownPlayerPosition);
    }

    private void ReturnToPatrol()
    {
        StopWaiting();

        currentState = AIState.Patrol;

        TryGoToNextPatrolPoint();
    }

    private void StopWaiting()
    {
        if (waitRoutine != null)
        {
            StopCoroutine(waitRoutine);
            waitRoutine = null;
        }

        isWaiting = false;
    }

    // =========================
    // DETECTION
    // =========================

    private bool CanSeePlayer()
    {
        if (player == null || eyePoint == null)
            return false;

        Vector2 directionToPlayer = (player.position - eyePoint.position).normalized;

        float distanceToPlayer = Vector2.Distance(eyePoint.position, player.position);

        if (distanceToPlayer > detectionRange)
            return false;

        float angle = Vector2.Angle(transform.right, directionToPlayer);

        if (angle > viewAngle / 2f)
            return false;

        RaycastHit2D hit = Physics2D.Raycast(
            eyePoint.position,
            directionToPlayer,
            detectionRange,
            visionMask
        );

        if (hit.collider == null)
            return false;

        return hit.collider.CompareTag("Player");
    }

    // =========================
    // FACING DIRECTION
    // =========================

    private void UpdateFacingDirection()
    {
        Vector2 velocity = agent.velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.right = velocity.normalized;
        }
    }

    // =========================
    // VISION CONE VISUAL
    // =========================

    
    private void SetupVisionCone()
    {
        if (!showVisionCone)
            return;

        GameObject coneObject = new GameObject("Vision Cone Visual");
        coneObject.transform.SetParent(transform);

        coneObject.transform.localPosition = new Vector3(0f, 0f, -0.05f);
        coneObject.transform.localRotation = Quaternion.identity;
        coneObject.transform.localScale = Vector3.one;

        coneObject.layer = gameObject.layer;

        visionConeMeshFilter = coneObject.AddComponent<MeshFilter>();
        visionConeRenderer = coneObject.AddComponent<MeshRenderer>();

        visionConeMesh = new Mesh();
        visionConeMesh.name = "Vision Cone Mesh";

        visionConeMeshFilter.mesh = visionConeMesh;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("Sprites/Default shader not found.");
            return;
        }

        if (visionConeMaterial == null)
        {
            visionConeMaterial = new Material(shader);
        }
        else
        {
            visionConeMaterial = new Material(visionConeMaterial);
            visionConeMaterial.shader = shader;
        }

        // White allows vertex colors to control the gradient.
        visionConeMaterial.color = Color.white;

        visionConeRenderer.material = visionConeMaterial;
        visionConeRenderer.sortingLayerName = "Default";
        visionConeRenderer.sortingOrder = 50;

        coneVertices = new Vector3[coneSegments + 2];
        coneTriangles = new int[coneSegments * 3];
        coneColors = new Color[coneSegments + 2];

        // Stronger red at the enemy's position.
        coneColors[0] = new Color(0.65f, 0.05f, 0.05f, 0.45f);

        // Fully transparent at the outer edge.
        for (int i = 1; i < coneColors.Length; i++)
        {
            coneColors[i] = new Color(0.65f, 0.05f, 0.05f, 0f);
        }

        for (int i = 0; i < coneSegments; i++)
        {
            coneTriangles[i * 3] = 0;
            coneTriangles[i * 3 + 1] = i + 2;
            coneTriangles[i * 3 + 2] = i + 1;
        }
    }


    private void LateUpdate()
    {
        UpdateVisionConeVisual();
    }

    
    private void UpdateVisionConeVisual()
    {
        if (!showVisionCone || eyePoint == null || visionConeMesh == null)
            return;

        coneVertices[0] = visionConeMeshFilter.transform.InverseTransformPoint(eyePoint.position);

        float angleStep = viewAngle / coneSegments;
        float startAngle = -viewAngle / 2f;

        for (int i = 0; i <= coneSegments; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 direction = Quaternion.Euler(0f, 0f, angle) * transform.right;

            float distance = detectionRange;

            if (coneObstacleMask.value != 0)
            {
                RaycastHit2D hit = Physics2D.Raycast(
                    eyePoint.position,
                    direction,
                    detectionRange,
                    coneObstacleMask
                );

                if (hit.collider != null)
                {
                    distance = hit.distance;
                }
            }

            Vector3 worldPoint = eyePoint.position + (Vector3)(direction.normalized * distance);

            coneVertices[i + 1] = visionConeMeshFilter.transform.InverseTransformPoint(worldPoint);
        }

        visionConeMesh.Clear();
        visionConeMesh.vertices = coneVertices;
        visionConeMesh.triangles = coneTriangles;

        // Apply gradient colors to the mesh.
        visionConeMesh.colors = coneColors;

        visionConeMesh.RecalculateNormals();
        visionConeMesh.RecalculateBounds();
    }


    // =========================
    // GIZMOS
    // =========================

    private void OnDrawGizmosSelected()
    {
        if (eyePoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(eyePoint.position, detectionRange);

        Vector3 leftBoundary =
            Quaternion.Euler(0, 0, -viewAngle / 2f) * transform.right;

        Vector3 rightBoundary =
            Quaternion.Euler(0, 0, viewAngle / 2f) * transform.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(eyePoint.position, leftBoundary * detectionRange);
        Gizmos.DrawRay(eyePoint.position, rightBoundary * detectionRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(eyePoint.position, transform.right * detectionRange);
    }
}
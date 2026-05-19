using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] NavMeshAgent navAgent;
    [SerializeField] Transform playerTransform;
    [SerializeField] Transform attackPoint;
    [SerializeField] Animator animator;
    [SerializeField] EnemyHealth enemyHealth;

    [Header("Layers")]
    [SerializeField] LayerMask terrainLayer;
    [SerializeField] LayerMask playerLayerMask;

    [Header("Patrol Settings")]
    public float patrolRadius;
    public Vector3 currentPatrolPoint;
    public bool hasPatrolPoint;
    
    [Header("Combat Settings")]
    public float attackCooldown = 1f;
    public bool isOnAttackCooldown;
    public float damage;

    [Header("Detection Ranges")]
    public float visionRange = 20f;
    public float engagementRange = 5f;

    public bool isPlayerVisible;
    public bool isPlayerInRange;

    void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        if (navAgent == null)
        {
            navAgent = GetComponent<NavMeshAgent>();
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // If enemy is hazed, stops all movement
        if (enemyHealth.isHazed)
        {
            navAgent.ResetPath();
            return;
        }
        

        DetectPlayer();
        UpdateBehaviorState();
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
            PerformAttack();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, engagementRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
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

        Vector3 potentialPoint = new Vector3(transform.position.x  + randomX, transform.position.y, transform.position.z + randomZ);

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
            FindPatrolPoint();
        }

        if (hasPatrolPoint)
        {
            navAgent.SetDestination(currentPatrolPoint);
            animator.SetBool("Walk", true);
        }

        if (Vector3.Distance(transform.position, currentPatrolPoint) < 1f)
        {
            hasPatrolPoint = false;
            navAgent.ResetPath();
            Debug.Log("this happens");
            animator.SetBool("Walk", false);
            animator.SetBool("Run", false);
        }
    }

    void PerformChase()
    {
        if (playerTransform != null)
        {
            navAgent.SetDestination(playerTransform.position);
            animator.SetBool("Run", true);
        }
    }

    void PerformAttack()
    {
        navAgent.SetDestination(transform.position);
        if (playerTransform != null)
        {
            transform.LookAt(playerTransform);
        }

        if(!isOnAttackCooldown)
        {
            // Attack
            animator.SetTrigger("Attack" + Random.Range(1,2));
            StartCoroutine(AttackCooldownRoutine());
        }
    }

    IEnumerator AttackCooldownRoutine()
    {
        isOnAttackCooldown = true;
        yield return new WaitForSeconds(attackCooldown);
        isOnAttackCooldown = false;
    }
}

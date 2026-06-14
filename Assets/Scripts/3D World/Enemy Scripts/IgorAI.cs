using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class IgorAI : EnemyAI
{
    [Header("Igor Special Smash Attack Settings")]
    [SerializeField] private float specialAttackCooldown = 5f;
    [SerializeField] private float leapForceUp = 8f;
    [SerializeField] private float leapForceForward = 12f;
    [SerializeField] private float leapRange = 10f;

    [SerializeField] private float smashRadius = 3.5f;
    [SerializeField] private float smashDamage = 25f;
    [SerializeField] private LayerMask damageableLayers;

    private bool isSpecialOnCooldown;
    private bool isLeaping;
    private Rigidbody rb;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
    }

    protected override void PerformAttack()
    {
        if (playerTransform == null || isLeaping)
            return;

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            playerTransform.position
        );

        // Close range = normal attacks
        if (distanceToPlayer <= attackRange)
        {
            base.PerformAttack();
        }
        // Mid range = leap smash
        else if (distanceToPlayer <= leapRange)
        {
            if (!isSpecialOnCooldown)
            {
                StartCoroutine(LeapSmashRoutine());
            }
        }

        // Beyond leapRange:
        // Let EnemyAI continue chasing normally.
    }

    protected override void PerformChase()
    {
        float distance =
            Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= leapRange &&
            distance > attackRange &&
            !isSpecialOnCooldown &&
            !isLeaping)
        {
            StartCoroutine(LeapSmashRoutine());
            return;
        }

        base.PerformChase();
    }

    private IEnumerator LeapSmashRoutine()
    {
        isLeaping = true;
        isSpecialOnCooldown = true;

        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);

        // Disable NavMeshAgent before physics jump
        if (navAgent.enabled && navAgent.isOnNavMesh)
        {
            navAgent.ResetPath();
            navAgent.enabled = false;
        }

        // Face player
        Vector3 lookPos = playerTransform.position;
        lookPos.y = transform.position.y;
        transform.LookAt(lookPos);

        // Play leap animation
        animator.SetTrigger("Rampage");

        // Windup
        yield return new WaitForSeconds(0.25f);

        if (rb != null)
        {
            rb.isKinematic = false;

            Vector3 direction =
                (playerTransform.position - transform.position).normalized;

            direction.y = 0f;

            Vector3 leapVelocity =
                (Vector3.up * leapForceUp) +
                (direction * leapForceForward);

            rb.AddForce(leapVelocity, ForceMode.Impulse);
        }

        // Wait until Igor leaves ground
        yield return new WaitForSeconds(0.1f);

        // Going up
        while (rb != null && rb.linearVelocity.y > 0.05f)
        {
            yield return null;
        }

        // Falling down
        while (rb != null && rb.linearVelocity.y < -0.1f)
        {
            yield return null;
        }

        // Landing impact
        DealAreaDamage();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Re-enable NavMeshAgent
        if (!navAgent.enabled)
        {
            navAgent.enabled = true;
        }

        if (navAgent.isOnNavMesh)
        {
            navAgent.Warp(transform.position);
            navAgent.ResetPath();
        }

        isLeaping = false;

        yield return new WaitForSeconds(specialAttackCooldown);
        isSpecialOnCooldown = false;
    }

    private void DealAreaDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(
            transform.position,
            smashRadius,
            damageableLayers
        );

        foreach (Collider hit in hitColliders)
        {
            if (hit.gameObject == gameObject)
                continue;

            IDamageable damageable =
                hit.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(smashDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, smashRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, leapRange);
    }
}
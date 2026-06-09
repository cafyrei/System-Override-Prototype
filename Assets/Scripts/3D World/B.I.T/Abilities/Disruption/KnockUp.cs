using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnockbackAoEAbility : ActiveAbility
{
    [Header("AoE Settings")]
    public float radius = 6f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Force Settings")]
    public float outwardForce = 5f; // Tweak these values in the inspector to feel right!
    public float upwardForce = 8f;

    [Header("Stun Settings")]
    public float stunDuration = 2f;
    public float groundCheckDelay = 0.2f; 

    private Transform player;

    protected override void Awake()
    {
        base.Awake();
        cooldown = 15f;
    }

    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
        if (input.Ability2Tap && CanUse())
        {
            player = movement.transform;
            ExecuteShockwave();
            Execute();
        }
    }

    private void ExecuteShockwave()
    {
        Vector3 center = player.position;
        Collider[] enemies = Physics.OverlapSphere(center, radius, enemyLayer);

        foreach (var enemy in enemies)
        {
            EnemyAI ai = enemy.GetComponentInParent<EnemyAI>();
            if (ai == null) continue;

            Rigidbody rb = enemy.GetComponentInParent<Rigidbody>();
            if (rb == null) continue;

            Vector3 dir = (enemy.transform.position - center).normalized;
            dir.y = 0; 

            Vector3 launchForce = (dir * outwardForce) + (Vector3.up * upwardForce);

            // Break Navmesh control
            ai.PrepareForPhysicsLaunch();

            // Launch
            rb.AddForce(launchForce, ForceMode.Impulse);

            // Track landing and apply stun directly to the EnemyAI component
            StartCoroutine(HandleLanding(ai, rb));
        }
    }

    private IEnumerator HandleLanding(EnemyAI ai, Rigidbody rb)
    {
        yield return new WaitForSeconds(groundCheckDelay);

        while (!IsGrounded(rb))
        {
            yield return null;
        }

        // Apply the stun directly to the EnemyAI script!
        ai.Stun(stunDuration);

        // Give control back to NavMesh
        ai.CompletePhysicsLaunch();
    }

    private bool IsGrounded(Rigidbody rb)
    {
        return Physics.Raycast(rb.position + Vector3.up * 0.1f, Vector3.down, 1.2f);
    }
}
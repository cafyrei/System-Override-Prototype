using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnockbackAoEAbility : ActiveAbility
{
    [Header("AoE Settings")]
    public float radius = 6f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Force Settings")]
    public float outwardForce = 3f;
    public float upwardForce = 6f;

    [Header("Stun Settings")]
    public float stunDuration = 2f;
    public float groundCheckDelay = 0.1f;

    private Transform player;

    protected override void Awake()
    {
        base.Awake();
        cooldown = 15f;
    }
    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
         
        if (input.Ability2Tap  && CanUse())
        {
            Debug.Log("Knockup Ability Casted");
            player = movement.transform;
            ExecuteShockwave();
            Execute();
        }

        if (!input.Ability2Tap) return;


    }

    private void ExecuteShockwave()
    {
        Vector3 center = player.position;

        Collider[] enemies = Physics.OverlapSphere(center, radius, enemyLayer);

        foreach (var enemy in enemies)
        {
            Rigidbody rb = enemy.GetComponent<Rigidbody>();
            if (rb == null) continue;

            // Direction away from player (pure radial knockback)
            Vector3 dir = (enemy.transform.position - center).normalized;

            // Reset for consistent behavior
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = false;

            Vector3 force = (dir * outwardForce) + (Vector3.up * upwardForce);

            rb.AddForce(force, ForceMode.Impulse);

            StartCoroutine(HandleLanding(enemy.gameObject, rb));
        }
    }

    private IEnumerator HandleLanding(GameObject enemy, Rigidbody rb)
    {
        yield return new WaitForSeconds(groundCheckDelay);

        // wait until grounded
        while (!IsGrounded(rb))
        {
            yield return null;
        }

        // ApplyStun(enemy);
    }

    private bool IsGrounded(Rigidbody rb)
    {
        return Physics.Raycast(rb.position, Vector3.down, 1.2f);
    }

    // private void ApplyStun(GameObject enemy)
    // {
    //     EnemyController controller = enemy.GetComponent<EnemyController>();

    //     if (controller != null)
    //     {
    //         controller.Stun(stunDuration);
    //     }
    // }
}
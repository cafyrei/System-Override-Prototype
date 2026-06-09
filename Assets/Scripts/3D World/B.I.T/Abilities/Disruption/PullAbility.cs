using System.Collections;
using UnityEngine;

public class PullAbility : ActiveAbility
{
    public float radius = 5f;
    public float force = 10f;
    public float delay = 0.1f;
    
    [Header("Incapacitation Settings")]
    [Tooltip("How long the physical pull movement lasts.")]
    public float pullDuration = 0.3f;
    [Tooltip("How long the enemy is stunned AFTER arriving.")]
    public float stunDuration = 1.5f; 

    [SerializeField] private LayerMask enemyLayer;
    private Collider[] lastDetectedEnemies;
    private Transform player;

    protected override void Awake()
    {
        base.Awake();
        cooldown = 12f;
    }

    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
        player = movement.transform;

        if (input.Ability1Tap && CanUse())
        {
            Debug.Log("Pull Ability Casted");
            StartCoroutine(PullWithDelay(movement));
            Execute();
        }
    }

    private IEnumerator PullWithDelay(PlayerMovement movement)
    {
        yield return new WaitForSeconds(delay);

        Vector3 center = movement.transform.position;

        lastDetectedEnemies = Physics.OverlapSphere(center, radius, enemyLayer);

        foreach (var enemy in lastDetectedEnemies)
        {
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
            {
                enemyAI.ApplyPull(center, force, pullDuration);
                
                enemyAI.Stun(pullDuration + stunDuration);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if(player == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(player.position, radius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(player.position, 0.2f);

        if (lastDetectedEnemies != null)
        {
            Gizmos.color = Color.red;
            foreach (var enemy in lastDetectedEnemies)
            {
                if (enemy != null)
                {
                    Gizmos.DrawLine(player.position, enemy.transform.position);
                }
            }
        }
    }
}
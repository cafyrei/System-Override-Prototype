using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] EnemyAI enemy;
    [SerializeField] EnemyHealth enemyHealth;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Overriden : {enemy.isOverridden} || isHazed: {enemyHealth.isHazed} || isDead: {enemyHealth.isDead}");

        if (other.gameObject.CompareTag("Player"))
        {

            if (enemy.isOverridden || enemyHealth.isHazed || enemyHealth.isDead) return;

            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(enemy.damage);
            health.PlayResetMeleeHit();
        }
    }
}

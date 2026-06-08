using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] EnemyAI enemy;

 void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(enemy.damage);
        }
    }
}

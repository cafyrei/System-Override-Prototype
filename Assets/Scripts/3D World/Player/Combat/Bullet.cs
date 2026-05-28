using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 50f;
    public float lifeTime = 300f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth health = collision.GetComponent<EnemyHealth>();
            EnemyAI enemyAI = collision.GetComponent<EnemyAI>();

            if (enemyAI.isOverridden) return;
            
            if (health != null)
            {
                health.TakeDamage(20f);
            }
        }
    }
}
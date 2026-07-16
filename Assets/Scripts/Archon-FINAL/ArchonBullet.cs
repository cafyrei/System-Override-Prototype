using UnityEngine;

public class ArchonBullet : MonoBehaviour
{
    public float speed = 30f;
    public float lifeTime = 5f;
    public float damage = 5f;
    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }

   void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(damage);
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

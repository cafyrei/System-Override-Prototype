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

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
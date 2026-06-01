using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 50f;
    public float lifeTime = 20f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().linearVelocity = -transform.forward * speed;
        Debug.Log("enemy shoot");
    }
}

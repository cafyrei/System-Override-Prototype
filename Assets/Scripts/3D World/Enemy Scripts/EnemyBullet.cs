using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 50f;
    public float lifeTime = 300f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().linearVelocity = -transform.forward * speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

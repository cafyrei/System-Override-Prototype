using UnityEngine;

public class CannonBall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;
    public float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Protection_Wall"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            return;
        }

        if (other.isTrigger)
            return;
    }
}
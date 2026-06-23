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
        // if (other.gameObject.CompareTag("Player") || other.gameObject.name.Contains("Cannon"))
        // {
        //     return; 
        // }

        if (other.gameObject.CompareTag("Protection_Wall"))
        {
            Destroy(other.gameObject); 
            Destroy(gameObject);       
        }
        else { Destroy(gameObject); } 
    }
}
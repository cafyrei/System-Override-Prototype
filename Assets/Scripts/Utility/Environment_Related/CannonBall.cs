using UnityEngine;

public class CannonBall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;
    public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Protection Wall
        if (other.CompareTag("Protection_Wall"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            return;
        }

        DataDrone drone = other.GetComponent<DataDrone>();

        if (drone != null)
        {
            drone.Hit();

            Destroy(gameObject);
            return;
        }
        
        if (other.isTrigger)
            return;
    }
}
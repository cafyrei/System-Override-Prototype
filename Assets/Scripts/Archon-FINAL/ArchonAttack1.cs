using UnityEngine;

public class ArchonAttack1 : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;
    public bool isActive = true;
    [SerializeField] private float damage = 2f;

    // Update is called once per frame
    void Update()
    {
        if (isActive)
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(damage);
        }
    }
}

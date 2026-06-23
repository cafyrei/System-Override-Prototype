using UnityEngine;

public class FallCatcher : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();

            if(enemy != null)
            {
                enemy.Die();
            }
        }

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player fell! Resetting...");
        }
    }
}
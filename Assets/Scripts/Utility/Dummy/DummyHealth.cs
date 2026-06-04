using UnityEngine;

public class DummyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private EnemyCounterManager dummyManager;

    void Start()
    {
        dummyManager = FindAnyObjectByType<EnemyCounterManager>();
        currentHealth = maxHealth;

        if (dummyManager == null)
        {
            Debug.LogError("DummyManager not found in the scene!");
        }   
    }

    void Update()
    {
        Debug.Log($"Dummy Health: {currentHealth}/{maxHealth}");
        Debug.Log($"Remaining Dummies: {dummyManager.remainingDummies} / 7");
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            dummyManager.OnDummyDestroyed();
            ObjectiveManager.Instance.AddProgress(1);
            Die();
        }
    }

    void Die()
    {

        Debug.Log("Dummy Destroyed!"); 
        Destroy(gameObject);
    }
}

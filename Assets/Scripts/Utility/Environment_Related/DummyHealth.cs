using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DummyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private EnemyCounterManager dummyManager;
    private Material[] material;
    private Color originalColor;

    void Start()
    {
        dummyManager = FindAnyObjectByType<EnemyCounterManager>();
        currentHealth = maxHealth;

        material = GetComponent<MeshRenderer>().materials;
        originalColor = material[1].GetColor("_BaseColor");

        if (dummyManager == null)
        {
            Debug.LogError("DummyManager not found in the scene!");
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        StartCoroutine(EnemyHit());

        if (currentHealth <= 0)
        {
            dummyManager.OnDummyDestroyed();
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Dummy Destroyed!");
        Destroy(gameObject);
    }

    IEnumerator EnemyHit()
    {
        material[1].SetColor("_BaseColor", Color.white);
        yield return new WaitForSeconds(0.1f);
        material[1].SetColor("_BaseColor", originalColor);
    }
}

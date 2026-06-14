using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Enemy Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Enemy Status")]
    public bool isHazed;
    public bool isDead;

    float chance = 1f;

    [Header("Health Point HUD")]
    [SerializeField] Image healthBar;

    private Animator animator;
    private Coroutine hazedCoroutine;
    private EnemyAI enemyAI;
    private Material material;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        enemyAI = GetComponent<EnemyAI>();
        material = GetComponentInChildren<Renderer>().material;
        
        if(null == healthBar)
        {
            Debug.LogError("Health bar reference is missing on " + gameObject.name);
        }
        
    }

    void Update()
    {
        if (!isDead && !isHazed)
        {
            StatusChecker();
        }

        if (enemyAI.isOverridden)
        {
            healthBar.fillAmount = 0f;
            return;
        }
        
        healthBar.fillAmount = currentHealth / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        StartCoroutine(EnemyHit());
    }

    void StatusChecker()
    {
        if (currentHealth <= 0 && !isHazed && !isDead)
        {
            // Enemy has 40% chance of being overriden by player 
            if (Random.value <= chance) EnterHazedState();
            else Die();
        }
    }

    void EnterHazedState()
    {
        isHazed = true;
        animator.SetBool("Hazed", true);
        hazedCoroutine = StartCoroutine(HazedWindowRoutine());
    }

    IEnumerator HazedWindowRoutine()
    {
        yield return new WaitForSeconds(5f);

        Die();
    }

    public void CancelHazeForOverride()
    {
        if (hazedCoroutine != null) StopCoroutine(hazedCoroutine);
        isHazed = false;

        currentHealth = maxHealth;

        animator.SetBool("Hazed", false);
        animator.SetBool("Death", false);

        animator.Play("Run");
    }

    public void Die()
    {
        isDead = true;
        isHazed = false;
        animator.SetBool("Hazed", false);
        animator.SetBool("Death", true);
        enemyAI.HidePanel();

        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        ObjectiveManager.Instance.AddProgress(1);
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    IEnumerator EnemyHit()
    {
        material.SetColor("_BaseColor", Color.red);
        yield return new WaitForSeconds(0.2f);
        material.SetColor("_BaseColor", Color.white);
    }
}
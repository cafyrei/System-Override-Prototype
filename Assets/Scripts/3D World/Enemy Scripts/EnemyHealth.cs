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

    [Header("Enemy Particles")]
    [SerializeField] ParticleSystem hitParticle;
    [SerializeField] ParticleSystem deathParticle;

    float chance = 1f;

    [Header("Health Point HUD")]
    [SerializeField] Image healthBar;
    [SerializeField] float healthBarLerpSpeed = 5f;
    float targetHealthFill;

    private Animator animator;
    private Coroutine hazedCoroutine;
    private EnemyAI enemyAI;
    private Material material;

    void Start()
    {
        currentHealth = maxHealth;
        targetHealthFill = maxHealth;

        animator = GetComponent<Animator>();
        enemyAI = GetComponent<EnemyAI>();
        material = GetComponentInChildren<SkinnedMeshRenderer>().material;

        if (null == healthBar)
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

        healthBar.fillAmount = Mathf.Lerp(healthBar.fillAmount, targetHealthFill, Time.deltaTime * healthBarLerpSpeed);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        if (enemyAI.isOverridden) return;

        currentHealth -= damage;
        targetHealthFill = currentHealth / maxHealth;

        ParticleSystem hitParticleGO = Instantiate(hitParticle, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        Destroy(hitParticleGO.gameObject, 3f);
        SoundManager.PlaySound(SoundType.ENEMY_HIT, Random.Range(0.3f, 0.5f));

        StartCoroutine(EnemyHit());
    }

    void StatusChecker()
    {
        if (currentHealth <= 0 && !isHazed && !isDead)
        {
            // Enemy has 40% chance of being overriden by player

            ObjectiveManager objectiveManager = FindAnyObjectByType<ObjectiveManager>();

            if (objectiveManager != null)
            {
                objectiveManager.AddEnemyProgress(1);
            }
            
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

        animator.SetBool("Walk", true);
        animator.SetBool("Run", true);
    }

    public void Die()
    {
        isDead = true;
        isHazed = false;
        animator.SetBool("Hazed", false);
        animator.SetTrigger("Death");
        enemyAI.HidePanel();
        
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.enabled = false;
        
        ParticleSystem deathParticleGO = Instantiate(deathParticle, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        Destroy(deathParticleGO.gameObject, 3f);
        SoundManager.PlaySound(SoundType.ENEMY_DEATH, 0.4f);
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    IEnumerator EnemyHit()
    {
        material.SetColor("_BASE_COLOR", Color.red);
        yield return new WaitForSeconds(0.2f);
        material.SetColor("_BASE_COLOR", Color.white);
    }
}
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Enemy Status")]
    public bool isHazed;
    public bool isDead;

    private Animator animator;
    private Coroutine hazedCoroutine;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isDead && !isHazed)
        {
            StatusChecker();
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            currentHealth -= 20f;
        }
    }

    void StatusChecker()
    {
        if (currentHealth <= 0 && !isHazed && !isDead)
        {
            EnterHazedState();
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

        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.enabled = false;
    }
}
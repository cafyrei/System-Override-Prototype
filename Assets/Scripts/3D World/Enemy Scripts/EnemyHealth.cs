using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public float maxHealth;
    public float currentHealth;

    [Header("Enemy Status")]
    public bool isHazed;
    public bool isDead;

    [Header("Animation Checks")]
    public bool hasSetHazedAnim;
    public bool hasSetDeathAnim;

    Animator animator;
    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        isHazed = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isHazed) return;
        DeathChecker();
    }

    // When player bullet hits the enemy
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            currentHealth -= 20f;
        }
    }

    // Checker if enemy is still alive
    void DeathChecker()
    {

        if (currentHealth <= 0)
        {
            if (!isHazed)
            {
                isHazed = true;
                StartCoroutine(DebugWindow());
            }

        }
    }

    // The window for debug override before dying
    IEnumerator DebugWindow()
    {
        if (!hasSetHazedAnim)
        {
            animator.SetBool("Hazed", true);
            hasSetHazedAnim = true;
        }
        
        yield return new WaitForSeconds(5);

        if (!hasSetDeathAnim)
        {
            animator.SetBool("Hazed", false);
            animator.SetBool("Death", true);
            isDead = true;
            hasSetDeathAnim = true;
        }
    }
}

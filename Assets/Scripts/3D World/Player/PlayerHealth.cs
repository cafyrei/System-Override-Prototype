using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] Animator animator;
    [Header("User Interface")]
    [SerializeField] Image healthBar;
    [SerializeField] Image healthBarGhost;
    [SerializeField] TextMeshProUGUI healthText;

    [Header("Health Points")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    float healCooldown = 20f;
    bool isHealing = false;

    [Header("HP Animation")]
    public float displayedHealth;
    public float easeHealth;
    public float lerpSpeed = 10f;
    public float lerpSpeedGhost = 3f;
    public float redBarValue = 20f;

    [Header("Booleans")]
    public bool isShielded;
    private bool hasHitPlayer = false;

    public bool hit;
    bool isDead;

    private float meleeHitCooldown = 0.8f;
    void Start()
    {
        displayedHealth = currentHealth;
    }
    void Update()
    {
        if (currentHealth <= 0)
        {
            if (isDead) return;
            PlayDeath();
        }

        if (currentHealth < maxHealth && !isHealing)
        {
            StartCoroutine(Heal());
        }
        displayedHealth = Mathf.Lerp(displayedHealth, currentHealth, Time.deltaTime * lerpSpeed);
        easeHealth = Mathf.Lerp(easeHealth, displayedHealth, Time.deltaTime * lerpSpeedGhost);

        healthBarGhost.fillAmount = easeHealth / maxHealth;
        healthBar.fillAmount = displayedHealth / maxHealth;
        healthText.text = Mathf.CeilToInt(currentHealth).ToString();

        if (currentHealth <= redBarValue) { healthText.color = Color.red;}
    }

    private void OnControllerColliderHit(ControllerColliderHit hit) {
        
        if (hit.gameObject.CompareTag("Hand"))
        {
            EnemyAI enemyAI = hit.gameObject.GetComponentInParent<EnemyAI>();
            EnemyAnimation animation = hit.gameObject.GetComponentInParent<EnemyAnimation>();

            if (enemyAI == null || animation == null) return;

            if (hasHitPlayer) return;

                TakeDamage(enemyAI.damage);
                hasHitPlayer = true;
                StartCoroutine(ResetMeleeHit());
        }

        if (hit.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(10f);
            Destroy(hit.gameObject);
        }
    }
    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        SoundManager.PlaySound(SoundType.HIT, Random.Range(0.5f,1f));
    }

    void PlayDeath()
    {
            animator.SetBool("Death", true);
            SoundManager.PlaySound(SoundType.DEATH);
            isDead = true;
    }

    IEnumerator ResetMeleeHit()
    {
    yield return new WaitForSeconds(meleeHitCooldown);
    hasHitPlayer = false;
    }

    IEnumerator Heal()
    {
        currentHealth += 5f;
        isHealing = true;
        yield return new WaitForSeconds(healCooldown);
        isHealing = false;
    }
}

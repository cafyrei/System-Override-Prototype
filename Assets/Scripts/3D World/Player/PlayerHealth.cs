using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("HP Animation")]
    public float displayedHealth;
    public float easeHealth;
    public float lerpSpeed = 10f;
    public float lerpSpeedGhost = 3f;
    public float redBarValue = 20f;

    [Header("Booleans")]
    public bool isShielded;

    public bool hit;
    bool isDead;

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
        // |||| Hit system placeholder ||||
        if (hit)
        {
            TakeDamage(2f);
            hit = false;
        }
        // ||||||||||||||||||||||||
        displayedHealth = Mathf.Lerp(displayedHealth, currentHealth, Time.deltaTime * lerpSpeed);
        easeHealth = Mathf.Lerp(easeHealth, displayedHealth, Time.deltaTime * lerpSpeedGhost);

        healthBarGhost.fillAmount = easeHealth / maxHealth;
        healthBar.fillAmount = displayedHealth / maxHealth;
        healthText.text = Mathf.CeilToInt(currentHealth).ToString();

        if (currentHealth <= redBarValue) { healthText.color = Color.red;}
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
}

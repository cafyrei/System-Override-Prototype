using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] Animator animator;
    [Header("User Interface")]
    [SerializeField] Image healthBar;
    [SerializeField] TextMeshProUGUI healthText;

    [Header("Health Points")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("HP Animation")]
    public float displayedHealth;
    public float lerpSpeed = 10f;
    public float redBarValue = 20f;

    [Header("Booleans")]
    public bool isShielded;

    public bool hit;
    bool isDead;

    [Header("Audio Clips")]
    [SerializeField] AudioClip[] hurtSound;
    [SerializeField] AudioClip deathSound;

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
        healthBar.fillAmount = displayedHealth / maxHealth;
        healthText.text = Mathf.CeilToInt(currentHealth).ToString();

        if (currentHealth <= redBarValue) { healthText.color = Color.red;}
    }
    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        SoundManager.instance.PlayRandomSoundFXClip(hurtSound, transform, Random.Range(0.5f, 0.8f));
    }

    void PlayDeath()
    {
            animator.SetBool("Death", true);
            SoundManager.instance.PlaySoundFXClip(deathSound, transform, Random.Range(0.5f, 0.8f));
            isDead = true;
    }
}

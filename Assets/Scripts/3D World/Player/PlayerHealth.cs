using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] private Animator animator;

    [Header("User Interface")]
    [SerializeField] private Image healthBar;
    [SerializeField] private Image healthBarGhost;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private VolumeProfile volumeProfile;

    private Vignette vignette;
    private Color initialColor;

    [Header("Health Points")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [SerializeField] private float healCooldown = 20f;
    [SerializeField] private float healAmount = 5f;

    private float nextHealTime;

    [Header("HP Animation")]
    public float displayedHealth;
    public float easeHealth;
    public float lerpSpeed = 10f;
    public float lerpSpeedGhost = 3f;
    public float redBarValue = 20f;

    [Header("Booleans")]
    public bool isShielded;
    public bool hit;

    private bool isDead;

    [Header("Melee Hit Cooldown")]
    [SerializeField] private float meleeHitCooldown = 0.8f;
    private bool hasHitPlayer;
    private float nextMeleeHitTime;

    [Header("Hit Overlay")]
    [SerializeField] private float hitOverlayIntensity = 0.4f;
    [SerializeField] private float hitOverlayDuration = 0.2f;

    private bool hitOverlayActive;
    private float hitOverlayEndTime;

    private int lastHealthTextValue = -1;
    private bool lastLowHealthState;

    private static readonly int DeathHash = Animator.StringToHash("Death");

    private void Start()
    {
        displayedHealth = currentHealth;
        easeHealth = currentHealth;

        if (healthText != null)
        {
            initialColor = healthText.color;
        }

        if (volumeProfile != null && volumeProfile.TryGet(out vignette))
        {
            vignette.intensity.Override(0f);
        }

        nextHealTime = Time.time + healCooldown;

        RefreshHealthText(true);
        RefreshHealthColor(true);
        RefreshHealthBars(true);
    }

    private void Update()
    {
        if (hit)
        {
            hit = false;
            TakeDamage(10f);
        }

        if (!isDead && currentHealth <= 0f)
        {
            PlayDeath();
        }

        if (!isDead)
        {
            HandleAutoHeal();
        }

        HandleHealthBarAnimation();
        HandleHitOverlayTimer();
        HandleMeleeCooldown();
    }

    private void HandleAutoHeal()
    {
        if (currentHealth >= maxHealth)
            return;

        if (Time.time < nextHealTime)
            return;

        Heal(healAmount);
        nextHealTime = Time.time + healCooldown;
    }

    private void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);

        RefreshHealthText(false);
        RefreshHealthColor(false);
    }

    private void HandleHealthBarAnimation()
    {
        if (Mathf.Approximately(displayedHealth, currentHealth) &&
            Mathf.Approximately(easeHealth, displayedHealth))
        {
            return;
        }

        displayedHealth = Mathf.Lerp(displayedHealth, currentHealth, Time.deltaTime * lerpSpeed);
        easeHealth = Mathf.Lerp(easeHealth, displayedHealth, Time.deltaTime * lerpSpeedGhost);

        if (Mathf.Abs(displayedHealth - currentHealth) < 0.01f)
            displayedHealth = currentHealth;

        if (Mathf.Abs(easeHealth - displayedHealth) < 0.01f)
            easeHealth = displayedHealth;

        RefreshHealthBars(false);
    }

    private void RefreshHealthBars(bool force)
    {
        float displayedFill = displayedHealth / maxHealth;
        float ghostFill = easeHealth / maxHealth;

        if (healthBar != null)
        {
            if (force || !Mathf.Approximately(healthBar.fillAmount, displayedFill))
                healthBar.fillAmount = displayedFill;
        }

        if (healthBarGhost != null)
        {
            if (force || !Mathf.Approximately(healthBarGhost.fillAmount, ghostFill))
                healthBarGhost.fillAmount = ghostFill;
        }
    }

    private void RefreshHealthText(bool force)
    {
        if (healthText == null)
            return;

        int healthValue = Mathf.CeilToInt(currentHealth);

        if (!force && healthValue == lastHealthTextValue)
            return;

        lastHealthTextValue = healthValue;

        healthText.SetText("{0}", healthValue);
    }

    private void RefreshHealthColor(bool force)
    {
        if (healthText == null)
            return;

        bool isLowHealth = currentHealth <= redBarValue;

        if (!force && isLowHealth == lastLowHealthState)
            return;

        lastLowHealthState = isLowHealth;
        healthText.color = isLowHealth ? Color.red : initialColor;
    }

    private void OnControllerColliderHit(ControllerColliderHit hitInfo)
    {
        if (hasHitPlayer)
            return;

        if (!hitInfo.gameObject.CompareTag("Hand"))
            return;

        EnemyAI enemyAI = hitInfo.gameObject.GetComponentInParent<EnemyAI>();

        if (enemyAI == null)
            return;

        if (enemyAI.isOverridden)
            return;

        TakeDamage(enemyAI.damage);

        hasHitPlayer = true;
        nextMeleeHitTime = Time.time + meleeHitCooldown;
    }

    private void HandleMeleeCooldown()
    {
        if (!hasHitPlayer)
            return;

        if (Time.time < nextMeleeHitTime)
            return;

        hasHitPlayer = false;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        if (isShielded)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        nextHealTime = Time.time + healCooldown;

        StartHitOverlay();

        SoundManager.PlaySound(SoundType.HIT, Random.Range(0.5f, 1f));

        RefreshHealthText(false);
        RefreshHealthColor(false);

        if (currentHealth <= 0f)
        {
            PlayDeath();
        }
    }

    private void PlayDeath()
    {
        if (isDead)
            return;

        if (animator != null)
        {
            animator.SetBool(DeathHash, true);
        }

        SoundManager.PlaySound(SoundType.DEATH);

        isDead = true;
    }

    private void StartHitOverlay()
    {
        if (vignette == null)
            return;

        hitOverlayActive = true;
        hitOverlayEndTime = Time.time + hitOverlayDuration;

        vignette.intensity.Override(hitOverlayIntensity);
    }

    private void HandleHitOverlayTimer()
    {
        if (!hitOverlayActive)
            return;

        if (Time.time < hitOverlayEndTime)
            return;

        hitOverlayActive = false;

        if (vignette != null)
        {
            vignette.intensity.Override(0f);
        }
    }
}
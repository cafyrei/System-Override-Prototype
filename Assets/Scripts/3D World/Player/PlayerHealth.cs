using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;


public class PlayerHealth : MonoBehaviour
{
    [Header("Player-Related")]
    [SerializeField] Animator animator;
    [Header("User Interface")]
    [SerializeField] Image healthBar;
    [SerializeField] Image healthBarGhost;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] VolumeProfile volumeProfile;
    [SerializeField] Volume volume;
    [SerializeField] GameObject defeatPanel;
    Vignette vignette;
    Color initialColor;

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
    PlayerMovement player;

    private float meleeHitCooldown = 0.8f;
    void Start()
    {
        displayedHealth = currentHealth;
        initialColor = healthText.color;
        player = GetComponent<PlayerMovement>();
        
        defeatPanel.SetActive(false);

        if (volumeProfile.TryGet<Vignette>(out vignette)) vignette.intensity.Override(0f);
    }
    void Update()
    {
        if (currentHealth <= 0)
        {
            if (isDead) return;
            StartCoroutine(PlayDeath());
        }

        if (hit) TakeDamage(10f);

        if (currentHealth < maxHealth && !isHealing)
        {
            StartCoroutine(Heal());
        }
        displayedHealth = Mathf.Lerp(displayedHealth, currentHealth, Time.deltaTime * lerpSpeed);
        easeHealth = Mathf.Lerp(easeHealth, displayedHealth, Time.deltaTime * lerpSpeedGhost);

        healthBarGhost.fillAmount = easeHealth / maxHealth;
        healthBar.fillAmount = displayedHealth / maxHealth;
        healthText.text = Mathf.CeilToInt(currentHealth).ToString();

        if (currentHealth <= redBarValue) { healthText.color = Color.red; }
        else { healthText.color = initialColor; }
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        StartCoroutine(HitOverlay());
        SoundManager.PlaySound(SoundType.HIT, Random.Range(0.5f, 1f));
    }



    IEnumerator PlayDeath()
    {
        isDead = true;

        animator.SetBool("Death", true);
        SoundManager.PlaySound(SoundType.DEATH);
        player.SetMovementState(false);
        defeatPanel.SetActive(true);

        yield return new WaitForSeconds(2f);

        try
        {
            LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
        }
        catch
        {
            SceneManager.LoadScene(gameObject.scene.name);
        }
        
    }

    public IEnumerator ResetMeleeHit()
    {
        yield return new WaitForSeconds(meleeHitCooldown);
        hasHitPlayer = false;
    }

    public void PlayResetMeleeHit() => StartCoroutine(ResetMeleeHit());

    IEnumerator Heal()
    {
        currentHealth = Mathf.Clamp(currentHealth + 5f, 0, maxHealth);
        isHealing = true;
        yield return new WaitForSeconds(healCooldown);
        isHealing = false;
    }

    IEnumerator HitOverlay()
    {
        volume.priority = 2;
        vignette.intensity.Override(0.4f);

        yield return new WaitForSeconds(0.2f);

        volume.priority = 0;
        vignette.intensity.Override(0f);
    }
}

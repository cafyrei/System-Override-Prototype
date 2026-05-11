using System.Collections;
using UnityEngine;

public class ShieldPassive : PassiveAbility
{
    PlayerInputHandler input;

    [Header("Shield Settings")]
    public float triggerThreshold = 0.3f;
    public float shieldDuration = 3f;

    [Header("Dome Visual")]
    public GameObject shieldPrefab;
    public float shieldRadius = 3f;
    public float spawnScaleSpeed = 5f;

    [Header("References")]
    [SerializeField] private Transform player;

    private PlayerHealth health;
    private GameObject activeShield;

    private bool isOnCooldown = false;
    private bool isShieldActive = false;

    void Start()
    {
        input = GetComponentInParent<PlayerInputHandler>();

        if(input == null)
        {
            Debug.Log("Player Input not found");
        }

        Activate();
    }

    public override void Activate()
    {
        
        if (player == null)
        {
            Debug.LogError("Player not assigned in ShieldPassive!");
            return;
        }

        health = player.GetComponent<PlayerHealth>();

        if (health == null)
        {
            Debug.LogError("PlayerHealth not found on player!");
            return;
        }

        enabled = true;
    }

    void Update()
    {
        if (health == null) return;

        if (isOnCooldown || isShieldActive || health.isShielded) return;

        float hpPercent = (float)health.currentHealth / health.maxHealth;

        // Passive trigger
        if (hpPercent <= triggerThreshold)
        {
            StartCoroutine(ShieldRoutine());
        }

        if (input.ExtraAbility3Tap)
        {
            Debug.Log("Deploying Shield");
            StartCoroutine(ShieldRoutine());
        }
    }

    private IEnumerator ShieldRoutine()
    {
        isOnCooldown = true;
        isShieldActive = true;
        health.isShielded = true;

        Debug.Log("Shield Activated");

        // Spawn shield as child of player
        activeShield = Instantiate(shieldPrefab, player);
        activeShield.transform.localPosition = Vector3.zero;
        activeShield.transform.localScale = Vector3.zero;

        Vector3 targetScale = Vector3.one * shieldRadius;

        // Smooth scale-up
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * spawnScaleSpeed;
            activeShield.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
            yield return null;
        }

        // Stay active
        yield return new WaitForSeconds(shieldDuration);

        // Destroy shield
        if (activeShield != null)
            Destroy(activeShield);

        health.isShielded = false;
        isShieldActive = false;

        Debug.Log("Shield Ended");

        // Cooldown
        yield return new WaitForSeconds(cooldown);

        isOnCooldown = false;
    }

    public override void Deactivate()
    {
        enabled = false;

        if (health != null)
            health.isShielded = false;

        if (activeShield != null)
            Destroy(activeShield);

        StopAllCoroutines();

        isShieldActive = false;
        isOnCooldown = false;
    }
}
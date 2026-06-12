using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))] // Automatically adds a local AudioSource to the gun object
public class FuturisticPistol : MonoBehaviour
{
    [Header("Bullet Instantiation")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float baseFireRate = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerMovement player;
    private PlayerCombat combat;
    private Animator animator;

    private bool isAiming;
    private float nextFireTime;

    public event System.Action OnShoot;

    private CinemachineCollisionImpulseSource impulseSource;

    [Header("Crosshair and Arm Rigging")]
    [SerializeField] private Rig aimRig;
    [SerializeField] private Image image;
    [SerializeField] private Color cooldownColor = Color.white;
    [SerializeField] private Color chargingColor = Color.cyan;

    [Header("Charge Gun Settings")]
    [SerializeField] private float chargeThreshold = 0.5f;
    [SerializeField] private float maxChargeTime = 3f;

    [Header("Charge Audio Customization")]
    [SerializeField] private AudioClip chargingSoundClip; // Assign your CHARGING audio clip here in the Inspector!
    [SerializeField] private AudioClip chargeMaxLoopClip;

    [Header("Charge Visual Customization")]
    [SerializeField] private GameObject chargeVfxPrefab; // Drag your VFX_ChargeVortex Prefab here!
    [SerializeField] private float maxLightIntensity = 5f;
    [SerializeField] private float maxParticleEmission = 150f;

    private GameObject activeChargeVfxInstance;
    private ParticleSystem chargeParticleSystem;
    private Light chargeLight;

    private bool isCharging;
    private float chargeTimer;

    // Local audio tracking fields
    private AudioSource localAudioSource;
    private bool isChargingSFXPlaying;

    private void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();
        player = GetComponentInParent<PlayerMovement>();

        impulseSource = GetComponent<CinemachineCollisionImpulseSource>();

        // Setup the local audio source safely
        localAudioSource = GetComponent<AudioSource>();
        localAudioSource.playOnAwake = false;
        localAudioSource.loop = true; // Make sure it loops smoothly while holding

        if (image != null)
        {
            image.fillAmount = 0f;
            image.color = cooldownColor;
        }
    }

    private void Update()
    {
        bool aimInput = player.canAim && inputHandler.AimHeld;

        if (aimInput && !isAiming)
            SoundManager.PlaySound(SoundType.AIM, 0.3f); // Uses your original SoundManager safely

        isAiming = aimInput;

        animator.SetBool("Aim", aimInput);
        aimRig.weight = aimInput ? 1f : 0f;

        if (!player.canAim)
        {
            StopChargeSFX();
            StopChargeVFX();
            return;
        }

        float finalFireRate = baseFireRate / combat.attackSpeed;

        if (image != null)
        {
            if (aimInput && inputHandler.AttackHeld && Time.time >= nextFireTime)
            {
                image.color = chargingColor;
                image.fillAmount = Mathf.Clamp01(chargeTimer / maxChargeTime);
            }
            else
            {
                image.color = cooldownColor;
                float remaining = nextFireTime - Time.time;
                image.fillAmount = Mathf.Clamp01(remaining / finalFireRate);
            }
        }

        // 1. NORMAL SHOT 
        if (aimInput &&
            inputHandler.AttackTap &&
            chargeTimer < chargeThreshold &&
            Time.time >= nextFireTime)
        {
            ExecuteNormalShot(finalFireRate);
        }

        bool isActuallyCharging = aimInput &&
                                  inputHandler.AttackHeld &&
                                  Time.time >= nextFireTime;

        if (isActuallyCharging)
        {
            // FIX: Clamp the chargeTimer so it stops increasing but maintains max value
            chargeTimer = Mathf.Min(chargeTimer + Time.deltaTime, maxChargeTime);

            // Enforce a 1-frame timing gap rule so tap fires don't generate bleed audio click artifacts
            if (!isChargingSFXPlaying && chargingSoundClip != null && chargeTimer > Time.deltaTime)
            {
                float savedVolume = PlayerPrefs.GetFloat("gameVolume", 1f);
                localAudioSource.volume = savedVolume;

                localAudioSource.clip = chargingSoundClip;
                localAudioSource.Play();
                isChargingSFXPlaying = true;
            }

            // Trigger the inward anime swirling vortex update
            if (chargeTimer > Time.deltaTime)
            {
                UpdateChargeVisuals();
            }
        }
        else
        {
            StopChargeSFX();
            StopChargeVFX();
        }

        // 3. CHARGED SHOT
        if (aimInput && inputHandler.AttackHoldReleased && Time.time >= nextFireTime)
        {
            if (chargeTimer >= chargeThreshold)
            {
                ExecuteChargedShot(finalFireRate);
            }
            else
            {
                ExecuteNormalShot(finalFireRate);
            }
        }

        if (!inputHandler.AttackHeld && chargeTimer > 0f)
        {
            if (!inputHandler.AttackHoldReleased)
            {
                ResetChargeState();
            }
        }
    }

    private void UpdateChargeVisuals()
    {
        // Instantiate the energy field container if it does not yet exist under the nozzle transform path
        if (activeChargeVfxInstance == null && chargeVfxPrefab != null)
        {
            activeChargeVfxInstance = Instantiate(chargeVfxPrefab, firePoint.position, firePoint.rotation, firePoint);
            chargeParticleSystem = activeChargeVfxInstance.GetComponent<ParticleSystem>();
            chargeLight = activeChargeVfxInstance.GetComponentInChildren<Light>();
        }

        float chargeRatio = Mathf.Clamp01(chargeTimer / maxChargeTime);

        // Turn up core point illumination values over execution lifetime
        if (chargeLight != null)
        {
            chargeLight.intensity = chargeRatio * maxLightIntensity;
        }

        // Increase particle collection count and scale vector velocities aggressively as weapon approaches max cap
        if (chargeParticleSystem != null)
        {
            var emission = chargeParticleSystem.emission;
            emission.rateOverTime = chargeRatio * maxParticleEmission;

            var velocityOverLifetime = chargeParticleSystem.velocityOverLifetime;
            velocityOverLifetime.speedModifier = Mathf.Lerp(-2.5f, -6.5f, chargeRatio);
        }
    }

    private void StopChargeVFX()
    {
        if (activeChargeVfxInstance != null)
        {
            Destroy(activeChargeVfxInstance);
            activeChargeVfxInstance = null;
            chargeParticleSystem = null;
            chargeLight = null;
        }
    }

    public void SetAimState(bool state)
    {
        if (!state)
        {
            isAiming = false;
            isCharging = false;

            animator.SetBool("Aim", false);
            aimRig.weight = 0f;

            ResetChargeState();
        }
    }

    private void ExecuteNormalShot(float cooldown)
    {
        StopChargeSFX();
        StopChargeVFX();

        animator.SetTrigger("Shoot");
        Shoot();
        OnShoot?.Invoke();

        nextFireTime = Time.time + cooldown;
        ResetChargeState();
    }

    private void ExecuteChargedShot(float cooldown)
    {
        StopChargeSFX();
        StopChargeVFX(); // Instantly tears down the vortex particles before the heavy sound plays

        animator.SetTrigger("Shoot");
        FireChargedShot();
        OnShoot?.Invoke();

        nextFireTime = Time.time + cooldown;
        ResetChargeState();
    }

    private void ResetChargeState()
    {
        StopChargeSFX();
        StopChargeVFX();
        chargeTimer = 0f;
        if (image != null)
        {
            image.color = cooldownColor;
        }
    }

    private void StopChargeSFX()
    {
        if (isChargingSFXPlaying)
        {
            localAudioSource.Stop();
            isChargingSFXPlaying = false;
        }
    }

    private void Shoot()
    {
        SoundManager.PlaySound(SoundType.SHOOT);

        Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation);

        impulseSource?.GenerateImpulse();
    }

    private void FireChargedShot()
    {
        Debug.Log("CHARGED SHOT!");
        SoundManager.PlaySound(SoundType.CHARGED_SHOOT);
        impulseSource?.GenerateImpulse();
    }
}
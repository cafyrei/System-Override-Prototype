using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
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
    [SerializeField] private AudioClip chargingSoundClip; 
    [SerializeField] private AudioClip chargeMaxLoopClip;

    [Header("Charge Visual Customization")]
    [SerializeField] private GameObject chargeVfxPrefab;
    [SerializeField] private float maxLightIntensity = 5f;
    [SerializeField] private float maxParticleEmission = 150f;

    private GameObject activeChargeVfxInstance;
    private ParticleSystem chargeParticleSystem;
    private Light chargeLight;

    // private bool isCharging;
    private float chargeTimer;

    private AudioSource localAudioSource;
    private bool isChargingSFXPlaying;

    private void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();
        player = GetComponentInParent<PlayerMovement>();

        impulseSource = GetComponent<CinemachineCollisionImpulseSource>();

        localAudioSource = GetComponent<AudioSource>();
        localAudioSource.playOnAwake = false;
        localAudioSource.loop = true; 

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
            SoundManager.PlaySound(SoundType.AIM, 0.3f); 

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

        // NORMAL SHOT 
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
            chargeTimer = Mathf.Min(chargeTimer + Time.deltaTime, maxChargeTime);

            if (!isChargingSFXPlaying && chargingSoundClip != null && chargeTimer > Time.deltaTime)
            {
                float savedVolume = PlayerPrefs.GetFloat("gameVolume", 1f);
                localAudioSource.volume = savedVolume;

                localAudioSource.clip = chargingSoundClip;
                localAudioSource.Play();
                isChargingSFXPlaying = true;
            }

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

        // CHARGED SHOT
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
        if (activeChargeVfxInstance == null && chargeVfxPrefab != null)
        {
            activeChargeVfxInstance = Instantiate(chargeVfxPrefab, firePoint.position, firePoint.rotation, firePoint);
            chargeParticleSystem = activeChargeVfxInstance.GetComponent<ParticleSystem>();
            chargeLight = activeChargeVfxInstance.GetComponentInChildren<Light>();
        }

        float chargeRatio = Mathf.Clamp01(chargeTimer / maxChargeTime);

        if (chargeLight != null)
        {
            chargeLight.intensity = chargeRatio * maxLightIntensity;
        }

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
            // isCharging = false;

            // animator.SetBool("Aim", false);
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
        StopChargeVFX();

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
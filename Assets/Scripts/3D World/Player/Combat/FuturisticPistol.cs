using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class FuturisticPistol : MonoBehaviour
{
    [Header("Bullet Instantiation (Normal Shot)")]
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
    [SerializeField] private Color maxChargeColor = Color.red; // Visual indicator for fully charged

    [Header("Charge Gun Settings")]
    [SerializeField] private float chargeThreshold = 0.5f;
    [SerializeField] private float maxChargeTime = 3f;

    [Header("Railgun Settings (Max Charge)")]
    [SerializeField] private LineRenderer railgunBeamPrefab; // Prefab with a LineRenderer and a script to fade it out
    [SerializeField] private GameObject railgunImpactVfxPrefab; // Impact explosion sparks/smoke
    [SerializeField] private float railgunRange = 100f;
    [SerializeField] private float railgunDamage = 100f; // Pass this to your damage system
    [SerializeField] private LayerMask hittableLayers;
    [SerializeField] private float railgunCameraImpulseForce = 2f; // Make the screen shake violent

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

    private float chargeTimer;

    private AudioSource localAudioSource;
    private bool isChargingSFXPlaying;
    private bool isMaxChargeLoopPlaying;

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

        // UI Crosshair Updates
        if (image != null)
        {
            if (aimInput && inputHandler.AttackHeld && Time.time >= nextFireTime)
            {
                // Turn red if fully charged, otherwise use charging color
                image.color = (chargeTimer >= maxChargeTime) ? maxChargeColor : chargingColor;
                image.fillAmount = Mathf.Clamp01(chargeTimer / maxChargeTime);
            }
            else
            {
                image.color = cooldownColor;
                float remaining = nextFireTime - Time.time;
                image.fillAmount = Mathf.Clamp01(remaining / finalFireRate);
            }
        }

        // NORMAL SHOT (Tap fire)
        if (aimInput &&
            inputHandler.AttackTap &&
            chargeTimer < chargeThreshold &&
            Time.time >= nextFireTime)
        {
            ExecuteNormalShot(finalFireRate);
        }

        // CHARGING LOGIC
        bool isActuallyCharging = aimInput && inputHandler.AttackHeld && Time.time >= nextFireTime;

        if (isActuallyCharging)
        {
            chargeTimer = Mathf.Min(chargeTimer + Time.deltaTime, maxChargeTime);

            UpdateChargeAudio();
            UpdateChargeVisuals();

        }
        else
        {
            StopChargeSFX();
            StopChargeVFX();
        }

        // RELEASE SHOT (Charged Shot vs Railgun)
        if (aimInput && inputHandler.AttackHoldReleased && Time.time >= nextFireTime)
        {
            if (chargeTimer >= maxChargeTime)
            {
                ExecuteRailgunShot(finalFireRate);
            }
            else if (chargeTimer >= chargeThreshold)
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

    private void UpdateChargeAudio()
    {
        float savedVolume = PlayerPrefs.GetFloat("gameVolume", 1f);
        localAudioSource.volume = savedVolume;

        // Switch to max charge looping sound if fully charged
        if (chargeTimer >= maxChargeTime)
        {
            if (!isMaxChargeLoopPlaying && chargeMaxLoopClip != null)
            {
                localAudioSource.Stop();
                localAudioSource.clip = chargeMaxLoopClip;
                localAudioSource.loop = true;
                localAudioSource.Play();
                isMaxChargeLoopPlaying = true;
                isChargingSFXPlaying = false;
            }
        }
        // Otherwise play standard build-up sound
        else if (!isChargingSFXPlaying && !isMaxChargeLoopPlaying && chargingSoundClip != null)
        {
            localAudioSource.clip = chargingSoundClip;
            localAudioSource.loop = false; // Usually charging builds up and ends or loops into the next phase
            localAudioSource.Play();
            isChargingSFXPlaying = true;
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

    private void ExecuteNormalShot(float cooldown)
    {
        ResetChargeState();
        animator.SetTrigger("Shoot");
        Shoot();
        OnShoot?.Invoke();
        nextFireTime = Time.time + cooldown;
    }

    private void ExecuteChargedShot(float cooldown)
    {
        ResetChargeState();
        animator.SetTrigger("Shoot");
        FireChargedShot();
        OnShoot?.Invoke();
        nextFireTime = Time.time + cooldown;
    }

    private void ExecuteRailgunShot(float cooldown)
    {
        ResetChargeState();

        // Triggers massive screen shake and animations
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse(firePoint.forward * railgunCameraImpulseForce);
        }

        animator.SetTrigger("Shoot"); // Replace with a "RailgunRecoil" trigger if you have one!
        FireRailgunBeam();
        OnShoot?.Invoke();

        // Give the railgun a longer operational cooldown multiplier if desired
        nextFireTime = Time.time + (cooldown * 1.5f);
    }

    private void FireRailgunBeam()
    {
        Debug.Log("RAILGUN DISCHARGED!");
        SoundManager.PlaySound(SoundType.CHARGED_SHOOT); // Swap out for a unique sound if available

        Vector3 beamEndPosition = firePoint.position + (firePoint.forward * railgunRange);

        Debug.DrawRay(firePoint.position, firePoint.forward * railgunRange, Color.red, 1f);

        // Raycast to calculate hit scanning
        if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, railgunRange, hittableLayers))
        {
            beamEndPosition = hit.point;

            if (hit.collider.GetComponentInParent<IDamageable>() is IDamageable target)
            {
                target.TakeDamage(100f);
            }
            

            // Spawn Impact VFX
            if (railgunImpactVfxPrefab != null)
            {
                Instantiate(railgunImpactVfxPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        if (railgunBeamPrefab != null)
        {
            LineRenderer beamInstance = Instantiate(railgunBeamPrefab, firePoint.position, Quaternion.identity);
            beamInstance.SetPosition(0, firePoint.position);
            beamInstance.SetPosition(1, beamEndPosition);
        }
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
        if (isChargingSFXPlaying || isMaxChargeLoopPlaying)
        {
            localAudioSource.Stop();
            isChargingSFXPlaying = false;
            isMaxChargeLoopPlaying = false;
        }
    }

    private void Shoot()
    {
        SoundManager.PlaySound(SoundType.SHOOT);
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        impulseSource?.GenerateImpulse(Vector3.one * 0.3f);
    }

    private void FireChargedShot()
    {
        SoundManager.PlaySound(SoundType.CHARGED_SHOOT);
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation); // Maybe a bigger bullet prefab?
        impulseSource?.GenerateImpulse(Vector3.one * 0.7f);
    }

    public void SetAimState(bool state)
    {
        if (!state)
        {
            isAiming = false;
            animator.SetBool("Aim", false);
            aimRig.weight = 0f;
            ResetChargeState();
        }
    }
}
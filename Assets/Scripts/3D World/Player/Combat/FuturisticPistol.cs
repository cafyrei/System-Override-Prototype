using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

public class FuturisticPistol : MonoBehaviour
{
    [Header("Bullet Instantiation")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float baseFireRate = 1f;

    DummyHealth dummyHealth;

    private PlayerInputHandler inputHandler;
    private PlayerMovement player;
    private PlayerCombat combat;
    private Animator animator;
    public bool canAim = true;
    private float nextFireTime;
    bool isAiming;

    public event System.Action OnShoot;
    private CinemachineCollisionImpulseSource impulseSource;

    [Header("Crosshair and Arm Rigging")]
    [SerializeField] Rig aimRig;
    [SerializeField] Image image;

    void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();
        player = GetComponentInParent<PlayerMovement>();

        impulseSource = GetComponent<CinemachineCollisionImpulseSource>();

        image.fillAmount = 0f;
    }

    void Update()
    {
        bool aimInput = player.canAim && inputHandler.AimHeld;

        if (aimInput && !isAiming)
            SoundManager.PlaySound(SoundType.AIM, 0.3f);

        isAiming = aimInput;

        animator.SetBool("Aim", aimInput);
        aimRig.weight = aimInput ? 1f : 0f;

        float remaining = nextFireTime - Time.time;
        image.fillAmount = Mathf.Clamp(remaining, 0f, 1f);

        if (!player.canAim)
            return;

        if (aimInput && Time.time >= nextFireTime && inputHandler.Attack)
        {
            animator.SetTrigger("Shoot");
            SoundManager.PlaySound(SoundType.SHOOT);
            Shoot();

            OnShoot?.Invoke();

            float finalFireRate = baseFireRate / combat.attackSpeed;
            nextFireTime = Time.time + finalFireRate;
        }
    }

    public void SetAimState(bool state)
    {
        canAim = state;

        if (!canAim)
        {
            isAiming = false;

            animator.SetBool("Aim", false);
            aimRig.weight = 0f;
        }
    }
    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }
    }
}
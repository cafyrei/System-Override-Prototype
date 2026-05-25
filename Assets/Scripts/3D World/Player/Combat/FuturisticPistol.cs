using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

public class FuturisticPistol : MonoBehaviour
{
    [Header("Bullet Instantiation")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float baseFireRate = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerCombat combat;
    private Animator animator;

    private float nextFireTime;

    bool isAiming;

    [Header("Crosshair and Arm Rigging")]
    [SerializeField] Rig aimRig;
    [SerializeField] Image image;
    
    [Header("Audio Clips")]
    [SerializeField] AudioClip[] fireSound;
    [SerializeField] AudioClip aimSound;
    

    void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();

        image.fillAmount = 0f;
    }

    void Update()
    {
        if (inputHandler.AimHeld && !isAiming)
        {
            SoundManager.instance.PlaySoundFXClip(aimSound, transform, Random.Range(0.5f, 0.8f));
        }
        
        isAiming = inputHandler.AimHeld;

        animator.SetBool("Aim", inputHandler.AimHeld);

        aimRig.weight = inputHandler.AimHeld ? 1f : 0f;

        if (inputHandler.AimHeld && Time.time >= nextFireTime && inputHandler.Attack)
        {
            animator.SetTrigger("Shoot");
            SoundManager.instance.PlayRandomSoundFXClip(fireSound, transform, Random.Range(0.5f, 0.8f));
            Shoot();

            float finalFireRate = baseFireRate / combat.attackSpeed;

            nextFireTime = Time.time + finalFireRate;
        }

        float remaining = nextFireTime - Time.time;
        image.fillAmount = Mathf.Clamp(remaining, 0f, 1f);

    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class FuturisticPistol : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float baseFireRate = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerCombat combat;
    private Animator animator;

    private float nextFireTime;

    [SerializeField] Rig aimRig;

    void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();
    }

    void Update()
    {
       
        animator.SetBool("Aim", inputHandler.AimHeld);

        aimRig.weight = inputHandler.AimHeld ? 1f : 0f;

        if (inputHandler.AimHeld && Time.time >= nextFireTime && inputHandler.Attack)
        {

            animator.SetTrigger("Shoot");
            Shoot();

            float finalFireRate = baseFireRate / combat.attackSpeed;

            nextFireTime = Time.time + finalFireRate;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
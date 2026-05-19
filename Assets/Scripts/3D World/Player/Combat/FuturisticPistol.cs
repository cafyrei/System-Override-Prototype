using UnityEngine;

public class FuturisticPistol : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float baseFireRate = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerCombat combat;
    private Animator animator;

    private float nextFireTime;

    void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
        animator = GetComponentInParent<Animator>();
    }

    void Update()
    {
       
        animator.SetBool("Aim", inputHandler.AimHeld);
        Debug.Log($"Aiming: {inputHandler.AimHeld}");

        if (inputHandler.AimHeld && Time.time >= nextFireTime && inputHandler.Attack)
        {

            Debug.Log("SHOOT");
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
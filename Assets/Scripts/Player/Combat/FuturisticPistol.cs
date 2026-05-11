using UnityEngine;

public class FuturisticPistol : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float baseFireRate = 1f;

    private PlayerInputHandler inputHandler;
    private PlayerCombat combat;

    private float nextFireTime;

    void Start()
    {
        inputHandler = GetComponentInParent<PlayerInputHandler>();
        combat = GetComponentInParent<PlayerCombat>();
    }

    void Update()
    {
        if(inputHandler.Attack)
            Debug.Log("Shoot with No Bullet");

        if (inputHandler.Attack && Time.time >= nextFireTime)
        {

            Debug.Log("Shoot with Bullet");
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
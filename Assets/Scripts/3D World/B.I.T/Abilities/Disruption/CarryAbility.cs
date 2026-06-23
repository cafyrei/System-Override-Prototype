using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarryAbility : ActiveAbility
{
    [Header("Detection")]
    public float radius = 5f;
    [Range(0f, 90f)] public float coneAngle = 45f;
    [SerializeField] private LayerMask carriableLayer;

    [Header("Hold Settings")]
    public float holdDistance = 3f;
    public float holdHeight = 1.5f;
    public float followSpeed = 5f;
    public int maxTargets = 3;

    [Header("Slam Settings")]
    public float slamForce = 15f;
    public float snapDelay = 0.05f;

    private Transform player;

    // private bool isHolding = false;

    private List<Rigidbody> liftedEnemies = new List<Rigidbody>();

    protected override void Awake()
    {
        base.Awake();
        cooldown = 5f;
    }

    
    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
        player = movement.transform;

        // Debug.Log("Carry Input " + input.ExtraAbility3Held);

        if (input.ExtraAbility3Held && CanUse())
        {
            Debug.Log("Carry Ability Casted");
            HandleLift(movement);
        }

        if (input.ExtraAbilityHoldReleased)
        {
            SlamEnemies();
            Execute();
        }
    }

    private void HandleLift(PlayerMovement movement)
    {
        Vector3 center = player.position;
        Vector3 forward = player.forward;

        Vector3 holdPoint = center + forward * holdDistance;

        Collider[] enemies = Physics.OverlapSphere(center, radius, carriableLayer);

        foreach (var enemy in enemies)
        {
            if (liftedEnemies.Count >= maxTargets)
                break;

            Vector3 dirToEnemy = (enemy.transform.position - center).normalized;
            float angle = Vector3.Angle(forward, dirToEnemy);

            if (angle > coneAngle) continue;

            Rigidbody rb = enemy.GetComponent<Rigidbody>();
            if (rb == null) continue;

            if (!liftedEnemies.Contains(rb))
            {
                liftedEnemies.Add(rb);
                rb.isKinematic = true; // full control
            }
        }


        for (int i = 0; i < liftedEnemies.Count; i++)
        {
            Rigidbody rb = liftedEnemies[i];
            if (rb == null) continue;


            Vector3 offset = new Vector3(
                (i - liftedEnemies.Count / 2f) * 0.5f,
                0,
                0
            );

            Vector3 targetPos = holdPoint + Vector3.up * holdHeight + offset;

            rb.position = Vector3.Lerp(
                rb.position,
                targetPos,
                followSpeed * Time.deltaTime
            );


            rb.rotation *= Quaternion.Euler(0f, 200f * Time.deltaTime, 0f);
        }
    }

    private void Update()
    {
        // Debug.Log("Carry Ability Status : " + isHolding);
    }

    private void SlamEnemies()
    {
        foreach (var rb in liftedEnemies)
        {
            if (rb == null) continue;
            StartCoroutine(SlamRoutine(rb));
        }

        liftedEnemies.Clear();
    }

    private IEnumerator SlamRoutine(Rigidbody rb)
    {
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(snapDelay);

        // strong downward slam
        rb.AddForce(Vector3.down * slamForce, ForceMode.Impulse);

        rb.AddForce(Random.insideUnitSphere * 2f, ForceMode.Impulse);
    }
}
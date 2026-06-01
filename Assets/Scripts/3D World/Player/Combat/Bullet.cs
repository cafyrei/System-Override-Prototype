using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 50f;
    public float lifeTime = 300f;
    private bool hasHit = false;

    public static int bullseyeHit;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }
    void OnTriggerEnter(Collider collision)
    {
        if (hasHit) return;

        if (collision.CompareTag("Enemy"))
        {
            hasHit = true;

            EnemyHealth health = collision.GetComponent<EnemyHealth>();
            EnemyAI enemyAI = collision.GetComponent<EnemyAI>();

            if (enemyAI != null && enemyAI.isOverridden)
                return;

            if (health != null)
            {
                health.TakeDamage(20f);
            }

            Destroy(gameObject);
            return;
        }

        if (collision.TryGetComponent(out TargetZone targetZone))
        {
            hasHit = true;
            
            string message = "";

            switch (targetZone.Zone)
            {
                case TargetZone.ZoneType.Bullseye:
                    ++bullseyeHit;
                    message = "BULLSEYE";
                    ObjectiveManager.Instance.AddProgress(1);
                    break;

                case TargetZone.ZoneType.Good:
                    message = "GOOD";
                    break;

                case TargetZone.ZoneType.Far:
                    message = "HIT";
                    break;
                case TargetZone.ZoneType.Missed:
                    message = "MISSED";
                    break;
            }

            HitPopupManager.Instance.ShowPopup(
                collision.transform.position,
                message
            );

            Destroy(gameObject);
        }
    }
}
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
        Debug.Log("Hit: " + collision.name);

        if (hasHit) return;

        hasHit = true;

        if (collision.CompareTag("Enemy"))
        {
            EnemyHealth health = collision.GetComponent<EnemyHealth>();
            EnemyAI enemyAI = collision.GetComponent<EnemyAI>();

            if (enemyAI != null && enemyAI.isOverridden)
                return;

            if (health != null)
                health.TakeDamage(20f);

            Destroy(gameObject);
            return;
        }

        if (collision.TryGetComponent(out TargetZone targetZone))
        {
            string message = "";

            switch (targetZone.Zone)
            {
                case TargetZone.ZoneType.Bullseye:
                    bullseyeHit++;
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
            return;
        }

        DummyHealth dummy = collision.GetComponentInParent<DummyHealth>();

        if (dummy != null)
        {
            Debug.Log($"Dummy took damage");

            dummy.TakeDamage(35f);
            Destroy(gameObject);
            return;
        } else
        {
            Debug.Log("Dummy is NULL");
        }

        Destroy(gameObject);
    }
}
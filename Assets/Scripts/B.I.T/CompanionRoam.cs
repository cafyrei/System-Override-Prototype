using UnityEngine;

public class CompanionRoam : MonoBehaviour
{
    public Transform companionAnchor;

    [Header("Movement")]
    public float radius = 2f;
    public float height = 2f;
    public float followSmoothTime = 0.4f;

    [Header("Reaction")]
    public float reactionDelay = 0.5f; // 👈 IMPORTANT

    private Vector3 targetPoint;
    private Vector3 velocity;

    private Vector3 lastAnchorPosition;
    private float moveTimer;

    void Start()
    {
        lastAnchorPosition = companionAnchor.position;
        PickNewPoint();
    }

    void Update()
    {
        if (companionAnchor == null) return;

        Vector3 movement = companionAnchor.position - lastAnchorPosition;

        // If player is moving, start counting delay
        if (movement.magnitude > 0.05f)
        {
            moveTimer += Time.deltaTime;

            if (moveTimer >= reactionDelay)
            {
                PickNewPoint();
                moveTimer = 0f;
            }
        }
        else
        {
            // reset timer if player stops
            moveTimer = 0f;
        }

        lastAnchorPosition = companionAnchor.position;

        Vector3 desiredPosition = companionAnchor.position + targetPoint;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            followSmoothTime
        );
    }

    void PickNewPoint()
    {
        Vector2 circle = Random.insideUnitCircle.normalized * radius;

        targetPoint = new Vector3(
            circle.x,
            height + Random.Range(-0.2f, 0.2f),
            circle.y
        );
    }
}
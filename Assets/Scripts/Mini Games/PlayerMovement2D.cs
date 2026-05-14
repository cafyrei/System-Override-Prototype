using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    private NavMeshAgent agent;

    [Header("Movement Settings")]
    public float moveSpeed = 10f;

    [Header("Input Setting")]
    [SerializeField] float sampleDistance = 0.5f;
    [SerializeField] LayerMask groundLayer;

    [SerializeField] private Player2DInput inputHandler;

    public static event System.Action<Vector3> OnGroundTouch;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = moveSpeed;

        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Update()
    {
        if (inputHandler.LeftClick)
        {

            Debug.Log("Left Clicked");

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, Mathf.Infinity, groundLayer);

            if (hit.collider != null)
            {
                Debug.Log("Raycast Inside Left Clicked");

                if (NavMesh.SamplePosition(hit.point, out NavMeshHit navMeshHit, sampleDistance, NavMesh.AllAreas))
                {
                    Debug.Log("Move Player");
                    agent.SetDestination(navMeshHit.position);

                    OnGroundTouch?.Invoke(navMeshHit.position);
                }
                else
                {
                    Debug.Log("Invalid NavMesh Position");
                }
            }
            else
            {
                Debug.Log("hit ray is null");
            }
        }
    }
}
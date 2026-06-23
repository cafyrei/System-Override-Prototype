using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class LoadCannon : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The tag assigned to your cannonball game objects.")]
    [SerializeField] private string cannonballTag = "Cannonball";
    
    [Tooltip("Reference to the Cannon Controller script on your cannon.")]
    [SerializeField] private CannonController cannonController;

    private void Start()
    {
        if (cannonController == null)
        {
            cannonController = GetComponentInParent<CannonController>();
        }

        if (cannonController == null)
        {
            Debug.LogWarning($"LoadCannon on {gameObject.name} is missing a CannonController reference!", this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(cannonballTag))
        {
            if (cannonController != null)
            {
                cannonController.LoadBullet(1);

                Debug.Log("Souten Kanbyo");

                Destroy(other.gameObject);
            }
        }
    }
}
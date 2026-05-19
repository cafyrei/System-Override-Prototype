using UnityEngine;

public class WorldCrosshairController : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] RectTransform crosshair;

    [SerializeField] Transform aimTarget;

    [SerializeField] float maxDistance = 100f;

    void Update()
    {
        // Get screen position of crosshair
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, crosshair.position);

        // Ray from camera through crosshair
        Ray ray = cam.ScreenPointToRay(screenPos);

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(maxDistance);
        }

        // Move invisible target object
        aimTarget.position = targetPoint;
    }
}
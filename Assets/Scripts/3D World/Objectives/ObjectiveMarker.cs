using UnityEngine;

public class ObjectiveMarker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform canvasRect;

    [Header("Marker")]
    [SerializeField] private RectTransform marker;

    [Header("Settings")]
    [SerializeField] private float screenPadding = 80f;

    private Transform target;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (marker != null)
            marker.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (marker == null)
            return;

        if (target == null)
        {
            marker.gameObject.SetActive(false);
            return;
        }

        marker.gameObject.SetActive(true);
        UpdateMarkerPosition();
    }

    private void UpdateMarkerPosition()
    {
        Vector3 screenPosition3D =
            playerCamera.WorldToScreenPoint(target.position);

        Vector2 screenPosition = new Vector2(
            screenPosition3D.x,
            screenPosition3D.y
        );

        Vector2 screenCenter = new Vector2(
            Screen.width * 0.5f,
            Screen.height * 0.5f
        );

        bool isBehindPlayer = screenPosition3D.z < 0f;

        bool isOnScreen =
            !isBehindPlayer &&
            screenPosition.x >= screenPadding &&
            screenPosition.x <= Screen.width - screenPadding &&
            screenPosition.y >= screenPadding &&
            screenPosition.y <= Screen.height - screenPadding;

        Vector2 finalScreenPosition;

        if (isOnScreen)
        {
            finalScreenPosition = screenPosition;
        }
        else
        {
            Vector2 direction =
                screenPosition - screenCenter;

            if (isBehindPlayer)
            {
                direction = -direction;
            }

            if (direction.sqrMagnitude < 0.001f)
            {
                direction = Vector2.down;
            }

            direction.Normalize();

            float horizontalLimit =
                (Screen.width * 0.5f) - screenPadding;

            float verticalLimit =
                (Screen.height * 0.5f) - screenPadding;

            float horizontalScale =
                Mathf.Abs(direction.x) > 0.001f
                ? horizontalLimit / Mathf.Abs(direction.x)
                : float.MaxValue;

            float verticalScale =
                Mathf.Abs(direction.y) > 0.001f
                ? verticalLimit / Mathf.Abs(direction.y)
                : float.MaxValue;

            float edgeDistance =
                Mathf.Min(horizontalScale, verticalScale);

            finalScreenPosition =
                screenCenter + direction * edgeDistance;
        }

        MoveMarkerToScreenPosition(finalScreenPosition);
    }

    private void MoveMarkerToScreenPosition(Vector2 screenPosition)
    {
        Camera canvasCamera = null;

        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            canvasCamera = canvas.worldCamera;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            canvasCamera,
            out Vector2 localPosition
        );

        marker.anchoredPosition = localPosition;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (marker != null)
            marker.gameObject.SetActive(target != null);
    }

    public void ClearTarget()
    {
        target = null;

        if (marker != null)
            marker.gameObject.SetActive(false);
    }

    public void ClearTargetIfCurrent(Transform checkTarget)
    {
        if (target == checkTarget)
        {
            ClearTarget();
        }
    }
}
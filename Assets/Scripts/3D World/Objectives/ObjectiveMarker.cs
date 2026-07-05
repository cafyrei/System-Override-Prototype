using UnityEngine;

public class ObjectiveMarker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform canvasRect;

    [Header("Marker")]
    [SerializeField] private RectTransform marker;
    [SerializeField] private RectTransform arrowIcon;

    [Header("Settings")]
    [SerializeField] private float screenPadding = 80f;

    private Transform target;
    private bool isActive;


    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        marker.gameObject.SetActive(false);
    }


    private void LateUpdate()
    {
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


        // ==============================
        // OBJECTIVE IS VISIBLE
        // ==============================

        if (isOnScreen)
        {
            finalScreenPosition = screenPosition;

            if (arrowIcon != null)
            {
                arrowIcon.gameObject.SetActive(false);
            }
        }


        // ==============================
        // OBJECTIVE IS OFF-SCREEN
        // OR BEHIND PLAYER
        // ==============================

        else
        {
            Vector2 direction =
                screenPosition - screenCenter;


            // Important:
            // WorldToScreenPoint becomes mirrored
            // when target is behind camera.
            if (isBehindPlayer)
            {
                direction = -direction;
            }


            // Target is almost perfectly
            // directly behind the camera.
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


            // Rotate arrow toward objective direction
            if (arrowIcon != null)
            {
                arrowIcon.gameObject.SetActive(true);

                float angle =
                    Mathf.Atan2(direction.y, direction.x)
                    * Mathf.Rad2Deg;

                // Assumes arrow sprite faces UP
                arrowIcon.rotation =
                    Quaternion.Euler(0f, 0f, angle - 90f);
            }
        }


        MoveMarkerToScreenPosition(finalScreenPosition);
    }


    private void MoveMarkerToScreenPosition(
        Vector2 screenPosition)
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


    // ==================================
    // SET NEW OBJECTIVE
    // ==================================

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        marker.gameObject.SetActive(target != null);
    }


    // ==================================
    // REMOVE OBJECTIVE
    // ==================================

    public void ClearTarget()
    {
        target = null;
        marker.gameObject.SetActive(false);
    }
}
using UnityEngine;
using UnityEngine.EventSystems;

public class DragDropPuzzleArrange : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Canvas canvas;

    [Header("Cursor Settings")]
    [Tooltip("The texture used when holding/dragging this item (e.g., a gripping hand)")]
    [SerializeField] private Texture2D draggingCursor;
    
    [Tooltip("The normal cursor texture to revert back to. (Leave empty for system default)")]
    [SerializeField] private Texture2D defaultCursor;

    [Tooltip("The clickable point inside your texture. Top-left is (0,0). For center click points on a 32x32 image, use (16,16).")]
    [SerializeField] private Vector2 cursorHotspot = Vector2.zero;

    public Transform OriginalParent { get; private set; }

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector3 originalScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
            Debug.LogError("Canvas not found in parent hierarchy.");

        originalScale = rectTransform.localScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        OriginalParent = transform.parent;

        ItemSlotPuzzle1 currentSlot = OriginalParent.GetComponent<ItemSlotPuzzle1>();
        if (currentSlot != null)
        {
            currentSlot.ResetSlot();
        }

        transform.SetParent(canvas.transform, true);

        // --- NEW: Change cursor to clicking/dragging texture ---
        if (draggingCursor != null)
        {
            Cursor.SetCursor(draggingCursor, cursorHotspot, CursorMode.Auto);
        }

        canvasGroup.alpha = 0.5f;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        Cursor.SetCursor(defaultCursor, cursorHotspot, CursorMode.Auto);

        if (transform.parent == canvas.transform)
        {
            SetInSlot(OriginalParent);
        }
    }

    public void SetInSlot(Transform slot)
    {
        if (slot == null) return;

        transform.SetParent(slot, false);

        rectTransform.anchorMin = new Vector2(0f, 0.5f);
        rectTransform.anchorMax = new Vector2(0f, 0.5f);
        rectTransform.pivot = new Vector2(0f, 0.5f);

        rectTransform.anchoredPosition = Vector2.zero;

        rectTransform.localScale = originalScale;
    }

    private void OnDisable()
    {
        // --- NEW: Safety Reset ---
        // If the puzzle gets closed or this item is hidden mid-drag, 
        // make sure the cursor texture resets so it's not stuck on screen.
        Cursor.SetCursor(defaultCursor, cursorHotspot, CursorMode.Auto);
    }
}
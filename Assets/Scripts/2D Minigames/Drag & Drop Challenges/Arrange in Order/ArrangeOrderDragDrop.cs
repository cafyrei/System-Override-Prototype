using UnityEngine;
using UnityEngine.EventSystems;

public class DragDropPuzzleArrange : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Canvas canvas;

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
}
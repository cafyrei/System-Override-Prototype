using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Canvas canvas;
    public RectTransform defaultHomePanel;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        if(canvas == null)
            Debug.LogError("Canvas not found in parent hierarchy of " + gameObject.name);

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        ItemSlot currentSlot = transform.parent.GetComponent<ItemSlot>();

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
            transform.SetParent(defaultHomePanel);
        }
    }

    public void SetInSlot(Transform slot)
    {

        transform.SetParent(slot);

        rectTransform.localPosition = Vector3.zero;
    }
}
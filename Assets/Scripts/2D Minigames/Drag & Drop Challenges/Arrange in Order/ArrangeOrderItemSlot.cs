using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemSlotPuzzle1 : MonoBehaviour, IDropHandler
{
    [SerializeField] private RawImage placeholderImage;
    [SerializeField] private string correctAnswer;

    public bool IsOccupied => transform.childCount > 0;

    private void Awake()
    {
        if (placeholderImage == null)
            placeholderImage = GetComponent<RawImage>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        DragDropPuzzleArrange draggedItem =
            eventData.pointerDrag.GetComponent<DragDropPuzzleArrange>();

        if (draggedItem == null) return;

        Transform incoming = draggedItem.transform;

        // Prevent dropping into same slot
        if (draggedItem.OriginalParent == transform)
        {
            draggedItem.SetInSlot(transform);
            return;
        }

        // If slot has item → swap
        if (transform.childCount > 0)
        {
            Transform existingItem = transform.GetChild(0);

            DragDropPuzzleArrange existingDrag =
                existingItem.GetComponent<DragDropPuzzleArrange>();

            if (existingDrag != null)
            {
                existingDrag.SetInSlot(draggedItem.OriginalParent);
            }
            else
            {
                existingItem.SetParent(draggedItem.OriginalParent, false);

                RectTransform rt = existingItem.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = Vector2.zero;
                }
            }
        }

        // Place dragged item
        draggedItem.SetInSlot(transform);

        if (placeholderImage != null)
            placeholderImage.enabled = false;
    }

    public void ResetSlot()
    {
        if (placeholderImage != null)
            placeholderImage.enabled = true;
    }

    public bool IsCorrect()
    {
        if (transform.childCount == 0) return false;

        ItemData data = transform.GetChild(0).GetComponent<ItemData>();

        return data != null && data.value == correctAnswer;
    }
}
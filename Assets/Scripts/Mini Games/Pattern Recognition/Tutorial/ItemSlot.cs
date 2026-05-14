using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor.Search;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public bool IsOccupied => transform.childCount > 0;
    private DragDrop dragScript;
    [SerializeField] private RawImage placeholderImage;

    private void Awake()
    {
        placeholderImage = GetComponent<RawImage>();

        if (placeholderImage == null)
            Debug.Log("No Image Place Holder Found");
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        DragDrop dragScript = droppedItem.GetComponent<DragDrop>();

        if (IsOccupied)
        {
            Transform currentItem = transform.GetChild(0);
            placeholderImage.enabled = false;
        }

        if (placeholderImage != null)
        {
            placeholderImage.enabled = false;
        }


        dragScript.SetInSlot(transform);
    }

    public void ResetSlot()
    {
        if (placeholderImage != null)
        {
            placeholderImage.enabled = true;
        }
    }
}
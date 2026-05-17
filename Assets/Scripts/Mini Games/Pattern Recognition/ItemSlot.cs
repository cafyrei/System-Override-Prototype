using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor.Search;
using System;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public bool IsOccupied => transform.childCount > 0;
    private DragDrop dragScript;
    [SerializeField] private RawImage placeholderImage;
    [SerializeField] private string correctAnswer;

    private void Awake()
    {
        placeholderImage = GetComponent<RawImage>();

        if (placeholderImage == null)
            Debug.Log("No Image Place Holder Found");
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        DragDrop dragScript = eventData.pointerDrag.GetComponent<DragDrop>();
        if (dragScript == null) return;

        if (transform.childCount > 0)
        {
            Transform oldItem = transform.GetChild(0);

            oldItem.SetParent(dragScript.defaultHomePanel);

            Debug.Log("Slot occupied: Moving " + oldItem.name + " back to home.");
        }

        dragScript.SetInSlot(transform);

        if (placeholderImage != null)
        {
            placeholderImage.enabled = false;
        }
    }
    public void ResetSlot()
    {
        if (placeholderImage != null)
        {
            placeholderImage.enabled = true;
        }
    }

    public bool IsCorrect()
    {
        if (transform.childCount == 0) return false;

        ItemData itemData = transform.GetChild(0).GetComponent<ItemData>();

        Debug.Log(itemData.value + " + " + correctAnswer);

        if (itemData != null)
        {
            return itemData.value == correctAnswer;
        }

        return false;
    }
}
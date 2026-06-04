using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemSlotPuzzle1 : MonoBehaviour, IDropHandler
{
    [Header("UI")]
    [SerializeField] private RawImage placeholderImage;
    [SerializeField] private Image answerEvaluationImage;

    [Header("Answer")]
    [SerializeField] private string correctAnswer;

    [Header("Evaluation Colors")]
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color wrongColor = Color.red;
    [SerializeField] private Color defaultColor = Color.white;

    public bool IsOccupied =>
        GetComponentInChildren<DragDropPuzzleArrange>() != null;

    private void Awake()
    {
        if (placeholderImage == null)
        {
            placeholderImage = GetComponent<RawImage>();
        }

        if (answerEvaluationImage == null)
        {
            Image[] images = GetComponentsInChildren<Image>(true);

            foreach (Image img in images)
            {
                if (img.gameObject != gameObject)
                {
                    answerEvaluationImage = img;
                    break;
                }
            }
        }

        ResetEvaluation();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        DragDropPuzzleArrange draggedItem =
            eventData.pointerDrag.GetComponent<DragDropPuzzleArrange>();

        if (draggedItem == null)
            return;

        Transform incoming = draggedItem.transform;

        if (draggedItem.OriginalParent == transform)
        {
            draggedItem.SetInSlot(transform);
            return;
        }

        DragDropPuzzleArrange existingItem =
            GetComponentInChildren<DragDropPuzzleArrange>();

        if (existingItem != null &&
            existingItem.transform != incoming)
        {
            existingItem.SetInSlot(draggedItem.OriginalParent);
        }

        draggedItem.SetInSlot(transform);

        if (placeholderImage != null)
        {
            placeholderImage.enabled = false;
        }

        ResetEvaluation();
    }

    public void ResetSlot()
    {
        if (placeholderImage != null)
        {
            placeholderImage.enabled = true;
        }

        ResetEvaluation();
    }

    public bool IsCorrect()
    {
        DragDropPuzzleArrange dragItem =
            GetComponentInChildren<DragDropPuzzleArrange>();

        if (dragItem == null)
            return false;

        ItemData data = dragItem.GetComponent<ItemData>();

        return data != null &&
               data.value == correctAnswer;
    }

    public void EvaluateSlot()
    {
        if (answerEvaluationImage == null)
            return;

        answerEvaluationImage.color =
            IsCorrect() ? correctColor : wrongColor;
    }

    public void ResetEvaluation()
    {
        if (answerEvaluationImage == null)
            return;

        answerEvaluationImage.color = defaultColor;
    }
}
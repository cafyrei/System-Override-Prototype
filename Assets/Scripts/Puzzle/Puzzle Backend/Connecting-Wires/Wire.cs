using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Wire : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private Image image;
    private RectTransform rectTransform;

    [Header("Wire Settings")]
    public bool isLeftWire;

    [Tooltip("Hidden answer key. Example: int, str, bool")]
    public string assignmentKey;

    private Color lineColor = Color.white;

    [SerializeField] private TMP_Text labelText;

    private bool isDragStarted;
    private bool isSuccess;

    private Vector2 pointerScreenPosition;

    private Wire connectedWire;
    private UIWireLine activeLine;

    public bool IsConnected => isSuccess;
    public RectTransform RectTransform => rectTransform;

    [Header("References")]
    [SerializeField] private WireTask wireTask;

    private void Awake()
    {
        image = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();

        if (wireTask == null)
            wireTask = GetComponentInParent<WireTask>();

        if (labelText == null)
            labelText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (activeLine == null) return;

        if (isSuccess && isLeftWire && connectedWire != null)
        {
            Vector2 startPos = wireTask.GetWireLocalPosition(this);
            Vector2 endPos = wireTask.GetWireLocalPosition(connectedWire);

            activeLine.Show();
            activeLine.DrawLine(startPos, endPos);
            return;
        }

        if (!isDragStarted) return;

        Vector2 start = wireTask.GetWireLocalPosition(this);
        Vector2 end = wireTask.ScreenToLineLocalPoint(pointerScreenPosition);

        activeLine.Show();
        activeLine.DrawLine(start, end);
    }

    public void SetData(string displayText, string key, Color neutralColor)
    {
        assignmentKey = key;
        lineColor = neutralColor;

        // if (labelText == null)
        //     labelText = GetComponentInChildren<TextMeshProUGUI>();

        if (labelText != null)
            labelText.text = displayText;

        // Keep every wire/button the same color.
        if (image == null)
            image = GetComponent<Image>();

        if (image != null)
            image.color = neutralColor;
    }

    public void ResetWire()
    {
        isDragStarted = false;
        isSuccess = false;
        connectedWire = null;

        if (activeLine != null)
        {
            Destroy(activeLine.gameObject);
            activeLine = null;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isLeftWire) return;
        if (isSuccess) return;

        isDragStarted = true;
        pointerScreenPosition = eventData.position;

        activeLine = wireTask.CreateLine(this);
        activeLine.SetColor(lineColor);
        activeLine.Show();

        wireTask.currentDraggedWire = this;
        wireTask.currentHoveredWire = null;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragStarted) return;

        pointerScreenPosition = eventData.position;
        wireTask.currentHoveredWire = wireTask.GetHoveredRightWire(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragStarted) return;

        Wire targetWire = wireTask.GetHoveredRightWire(eventData);

        if (targetWire != null && wireTask.CanConnect(this, targetWire))
        {
            ConnectTo(targetWire);
            wireTask.RegisterConnection(this, targetWire);
        }
        else
        {
            if (activeLine != null)
            {
                Destroy(activeLine.gameObject);
                activeLine = null;
            }
        }

        isDragStarted = false;
        wireTask.currentDraggedWire = null;
        wireTask.currentHoveredWire = null;
    }

    private void ConnectTo(Wire targetWire)
    {
        connectedWire = targetWire;
        isSuccess = true;
        isDragStarted = false;

        targetWire.MarkAsConnected(this);

        if (activeLine != null)
        {
            activeLine.SetColor(lineColor);
            activeLine.Show();

            Vector2 startPos = wireTask.GetWireLocalPosition(this);
            Vector2 endPos = wireTask.GetWireLocalPosition(targetWire);

            activeLine.DrawLine(startPos, endPos);
        }
    }

    private void MarkAsConnected(Wire otherWire)
    {
        connectedWire = otherWire;
        isSuccess = true;
    }
}
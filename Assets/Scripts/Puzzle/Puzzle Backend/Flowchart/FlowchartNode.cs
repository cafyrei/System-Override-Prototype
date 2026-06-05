using UnityEngine;
using UnityEngine.EventSystems;

public class FlowchartNode : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public ImageSwitcher imageSwitcher; 
    private FlowchartManager manager;

    private Vector2 pointerDownPosition;
    private bool isDraggingLine = false;
    [Tooltip("Minimum pixels the mouse must move to be considered a drag instead of a click.")]
    public float dragThreshold = 10f; 

    void Start()
    {
        manager = FindAnyObjectByType<FlowchartManager>();
        if (imageSwitcher == null) imageSwitcher = GetComponent<ImageSwitcher>();
    }

    public FlowNodeType GetCurrentType()
    {
        return imageSwitcher.GetCurrentNodeType();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pointerDownPosition = eventData.position;
        isDraggingLine = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Check if player crossed the threshold to start pulling a line
        if (!isDraggingLine && Vector2.Distance(pointerDownPosition, eventData.position) > dragThreshold)
        {
            isDraggingLine = true;
            DynamicLineDrawer.Instance.StartDrawing(this, eventData.position);
            return;
        }

        if (isDraggingLine)
        {
            DynamicLineDrawer.Instance.UpdateDrawing(eventData.position);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
        Debug.Log("POINTER UP");
        
        if (!isDraggingLine)
        {
            if (imageSwitcher != null)
            {
                imageSwitcher.ChangeImage();
                if (manager != null)
                {
                    manager.NotifyShapeChanged(this);
                }
            }
            return;
        }

        // Handle dropping an active line connection
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            FlowchartNode targetNode = eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<FlowchartNode>();
            
            if (targetNode != null && targetNode != this)
            {
                DynamicLineDrawer.Instance.EndDrawing(targetNode);
                isDraggingLine = false;
                return;
            }
        }

        DynamicLineDrawer.Instance.CancelDrawing();
        isDraggingLine = false;
    }
}
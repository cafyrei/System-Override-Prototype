using UnityEngine;
using UnityEngine.EventSystems;

public class FlowchartNode : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerClickHandler
{
    public ImageSwitcher imageSwitcher; 
    private FlowchartManager manager;

    void Start()
    {
        manager = FindAnyObjectByType<FlowchartManager>();
        if (imageSwitcher == null) imageSwitcher = GetComponent<ImageSwitcher>();
    }

    public FlowNodeType GetCurrentType()
    {
        return imageSwitcher.GetCurrentNodeType();
    }

    // NEW: Triggers when the player clicks the button normally to switch shapes
    public void OnPointerClick(PointerEventData eventData)
    {
        // Don't trigger shape change if they were actively dragging a line
        if (eventData.dragging) return;

        if (imageSwitcher != null)
        {
            imageSwitcher.ChangeImage(); // Rotate the shape
            
            // Tell the manager to refresh data because our shape changed!
            if (manager != null)
            {
                manager.NotifyShapeChanged(this);
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        DynamicLineDrawer.Instance.StartDrawing(this, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        DynamicLineDrawer.Instance.UpdateDrawing(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            FlowchartNode targetNode = eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<FlowchartNode>();
            
            if (targetNode != null && targetNode != this)
            {
                DynamicLineDrawer.Instance.EndDrawing(targetNode);
                return;
            }
        }

        DynamicLineDrawer.Instance.CancelDrawing();
    }
}
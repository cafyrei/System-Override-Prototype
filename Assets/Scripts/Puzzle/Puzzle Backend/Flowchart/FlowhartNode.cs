using UnityEngine;
using UnityEngine.EventSystems;

public class FlowchartNode : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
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
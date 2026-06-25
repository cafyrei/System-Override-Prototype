using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] Slider slider;
    public void OnEndDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();

        if (slider != null) {
            if (slider.value != slider.maxValue) {
                slider.value = slider.minValue;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();
    }
}

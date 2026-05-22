using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2f, 0);

    private Camera mainCamera;
    private RectTransform rectTransform;

    private void Awake()
    {
        mainCamera = Camera.main;
        rectTransform = GetComponent<RectTransform>();
    }
   
    void LateUpdate()
    {
        if (target == null || mainCamera == null) return;

        Vector3 worldPosition = target.position + offset;   
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);  

        bool visible = screenPosition.z > 0;

        gameObject.SetActive(visible);

        if (visible)
        {
            rectTransform.position = screenPosition;
        }
    }
}

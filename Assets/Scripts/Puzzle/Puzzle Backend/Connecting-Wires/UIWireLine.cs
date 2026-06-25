using UnityEngine;
using UnityEngine.UI;

public class UIWireLine : MonoBehaviour
{
    [SerializeField] private RectTransform lineRect;
    [SerializeField] private Image lineImage;

    private void Awake()
    {
        if (lineRect == null)
            lineRect = GetComponent<RectTransform>();

        if (lineImage == null)
            lineImage = GetComponent<Image>();

        if (lineImage != null)
            lineImage.raycastTarget = false;
    }

    public void SetColor(Color color)
    {
        if (lineImage != null)
            lineImage.color = color;
    }

    public void DrawLine(Vector2 startPos, Vector2 endPos)
    {
        Vector2 direction = endPos - startPos;
        float distance = direction.magnitude;

        lineRect.sizeDelta = new Vector2(distance, lineRect.sizeDelta.y);
        lineRect.anchoredPosition = startPos + direction * 0.5f;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        lineRect.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
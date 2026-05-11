using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModuleWheelSelector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private BitManager bitManager;
    [SerializeField] private PlayerCamera playerCamera;

    [Header("UI")]
    [SerializeField] private GameObject wheelPanel;
    [SerializeField] private RectTransform selector;

    [Header("Slices")]
    [SerializeField] private Image[] sliceImages;

    [Header("Preview")]
    [SerializeField] private TMP_Text previewText;
    [SerializeField] private Image previewImage;

    [Header("Module Data")]
    [SerializeField] private ModuleType[] moduleTypes;
    [SerializeField] private string[] moduleNames;
    [SerializeField] private Sprite[] moduleIcons;

    [Header("Settings")]
    [SerializeField] private float selectorDistance = 200f;
    [SerializeField] private float selectorSmoothTime = 0.05f;
    [SerializeField] private float animationSpeed = 12f;
    [SerializeField] private float slowTimeScale = 0.2f;
    [SerializeField] private float wheelSensitivity = 0.02f;
    [SerializeField] private float mouseSpeed = 8f;
    [SerializeField] private float deadzone = 0.01f;

    private int currentIndex;
    private bool wheelOpen;

    private float defaultSensitivity;

    private Vector2 currentSelectorVelocity;

    // VIRTUAL CURSOR
    private Vector2 virtualCursor;

    private void Start()
    {
        wheelPanel.SetActive(false);

        defaultSensitivity = playerCamera.Sensitivity;

        ResetPreview();
    }

    private void Update()
    {
        if (inputHandler == null)
            return;

        // OPEN
        if (inputHandler.MenuHeld && !wheelOpen)
        {
            OpenWheel();
        }

        // UPDATE
        if (wheelOpen)
        {
            UpdateSelection();
        }

        // CLOSE
        if (!inputHandler.MenuHeld && wheelOpen)
        {
            ConfirmSelection();
            CloseWheel();
        }
    }

    private void OpenWheel()
    {
        wheelOpen = true;

        wheelPanel.SetActive(true);

        currentSelectorVelocity = Vector2.zero;

        // RESET CURSOR
        virtualCursor = Vector2.up * selectorDistance;

        playerCamera.Sensitivity = wheelSensitivity;

        Time.timeScale = slowTimeScale;

        Cursor.visible = false;

        UpdatePreview(currentIndex);
    }

    private void CloseWheel()
    {
        wheelOpen = false;

        wheelPanel.SetActive(false);

        playerCamera.Sensitivity = defaultSensitivity;

        Time.timeScale = 1f;
    }

    private void UpdateSelection()
    {
        Vector2 lookInput = inputHandler.Look;

        // MOUSE MOVEMENT -> VIRTUAL STICK
        virtualCursor += lookInput * mouseSpeed;

        // LIMIT RANGE
        virtualCursor = Vector2.ClampMagnitude(
            virtualCursor,
            selectorDistance
        );

        // DEADZONE
        if (virtualCursor.magnitude < deadzone)
        {
            selector.anchoredPosition = Vector2.Lerp(
                selector.anchoredPosition,
                Vector2.zero,
                Time.unscaledDeltaTime * animationSpeed
            );

            return;
        }

        Vector2 direction = virtualCursor.normalized;

        // ANGLE
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        if (angle < 0)
            angle += 360f;

        // SLICE SIZE
        float sliceSize = 360f / moduleTypes.Length;

        float adjustedAngle = angle + 90f;

        if (adjustedAngle >= 360f)
            adjustedAngle -= 360f;

        currentIndex = Mathf.FloorToInt(adjustedAngle / sliceSize);

        currentIndex %= moduleTypes.Length;

        // UPDATE PREVIEW
        UpdatePreview(currentIndex);

        // TARGET POSITION
        Vector2 targetPosition =
            direction * selectorDistance;

        // SMOOTH POSITION
        selector.anchoredPosition = Vector2.SmoothDamp(
            selector.anchoredPosition,
            targetPosition,
            ref currentSelectorVelocity,
            selectorSmoothTime
        );

        // SMOOTH ROTATION
        selector.rotation = Quaternion.Lerp(
            selector.rotation,
            Quaternion.Euler(0, 0, angle - 90f),
            Time.unscaledDeltaTime * 15f
        );

        HighlightSlices();
    }

    private void HighlightSlices()
    {
        for (int i = 0; i < sliceImages.Length; i++)
        {
            bool isSelected = i == currentIndex;

            Color targetColor =
                isSelected
                ? Color.white
                : Color.gray;

            Vector3 targetScale =
                isSelected
                ? Vector3.one * 1.1f
                : Vector3.one;

            // SMOOTH COLOR
            sliceImages[i].color = Color.Lerp(
                sliceImages[i].color,
                targetColor,
                Time.unscaledDeltaTime * animationSpeed
            );

            // SMOOTH SCALE
            sliceImages[i].transform.localScale = Vector3.Lerp(
                sliceImages[i].transform.localScale,
                targetScale,
                Time.unscaledDeltaTime * animationSpeed
            );
        }
    }

    private void UpdatePreview(int index)
    {

        if (moduleNames == null ||
            moduleIcons == null)
            return;

        Debug.Log("Module Names Count : " + moduleNames.Length);
        Debug.Log("Module Icons Count : " + moduleIcons.Length);

        if (index < 0 ||
            index >= moduleNames.Length ||
            index >= moduleIcons.Length)
            return;

        Debug.Log("Preview Updated: " + moduleNames[index]);

        if (previewText != null)
        {
            previewText.text = moduleNames[index];
        }

        if (previewImage != null)
        {
            previewImage.sprite = moduleIcons[index];
            previewImage.enabled = true;
        }
    }

    private void ResetPreview()
    {
        if (previewText != null)
        {
            previewText.text = "";
        }

        if (previewImage != null)
        {
            previewImage.sprite = null;
            previewImage.enabled = false;
        }
    }

    private void ConfirmSelection()
    {
        if (bitManager == null)
            return;

        if (currentIndex < 0 || currentIndex >= moduleTypes.Length)
            return;

        ModuleType selectedModule = moduleTypes[currentIndex];

        bitManager.SwitchModule(selectedModule);

        Debug.Log("Selected Module: " + selectedModule);
    }
}
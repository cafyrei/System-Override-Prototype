using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModuleWheelSelector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private BitManager bitManager;

    [Header("UI")]
    [SerializeField] private GameObject wheelPanel;
    [SerializeField] private GameObject[] existingUI;
    [SerializeField] private RectTransform selector;
    // GameObject instantiatedWheelPanel;

    [Header("Slices")]
    [SerializeField] private Image[] sliceImages;
    // [SerializeField] string[] sliceImagesNames = {"Defense Module", "Distruption Module", "Support Module"};

    [Header("Preview")]
    [SerializeField] private TMP_Text previewText;
    [SerializeField] private Image previewImage;

    [Header("Modules")]
    [SerializeField] private ModuleType[] moduleTypes;
    [SerializeField] private string[] moduleNames;
    [SerializeField] private Sprite[] moduleIcons;

    [Header("Wheel Settings")]
    [SerializeField] private float selectorDistance = 200f;
    [SerializeField] private float selectorSmoothSpeed = 15f;
    [SerializeField] private float cursorSpeed = 1200f;
    [SerializeField] private float deadzone = 25f;      

    [Header("Time")]
    [SerializeField] private float slowTimeScale = 0.2f;

    [Header("Audio")]
    [SerializeField] private AudioClip skillSound;

    private bool wheelOpen;
    private Vector2 wheelDirection;
    private int currentIndex;

    private Vector2 virtualCursor;
    private Vector2 currentSelectorPosition;

    private void Start()
    {
        ValidateSetup();
        wheelPanel.SetActive(false);
        ResetPreview();
    }

    private void Update()
    {
        if (playerMovement != null && playerMovement.isInPuzzle)
            return;

        if (inputHandler.MenuHeld)
        {
            if (!wheelOpen)
                OpenWheel();

            UpdateSelection();
        }
        else
        {
            if (wheelOpen)
                CloseWheel();
        }
    }

    private void ValidateSetup()
    {
        if (moduleTypes.Length != moduleNames.Length ||
            moduleTypes.Length != moduleIcons.Length ||
            moduleTypes.Length != sliceImages.Length)
        {
            Debug.LogError("[ModuleWheelSelector] Array lengths do not match!");
        }

        // selector = wheelPanel.transform.GetChild(0).transform.Find("Selector").GetComponent<RectTransform>();
        // previewText = wheelPanel.transform.GetChild(0).transform.Find("Selected Name").GetComponent<TMP_Text>();
        // previewImage = wheelPanel.transform.GetChild(0).transform.Find("Selected Icon").GetComponent<Image>();

        // sliceImages = new Image[sliceImagesNames.Length];

        // for (int i = 0; i < sliceImagesNames.Length; i++)
        // {
        //     sliceImages[i] = wheelPanel.transform.GetChild(0).transform.Find(sliceImagesNames[i]).GetComponent<Image>();

        //     if (sliceImages[i] == null)
        //     {
        //         Debug.LogError($"[ModuleWheelSelector] Slice image '{sliceImagesNames[i]}' not found in the wheel panel.");
        //     }
        // }
    }

    private void OpenWheel()
    {
        if (wheelOpen) return;

        wheelOpen = true;
        CanvasManager.Instance.SetCanvasState(false);
        wheelPanel.SetActive(true);

        Time.timeScale = slowTimeScale;

        wheelDirection = Vector2.zero;
        virtualCursor = Vector2.zero;
        currentSelectorPosition = Vector2.zero;
        currentIndex = -1;

        selector.anchoredPosition = Vector2.zero;
        ResetPreview();
    }

    private void CloseWheel()
    {
        if (!wheelOpen) return;

        wheelOpen = false;
        CanvasManager.Instance.SetCanvasState(true);
        wheelPanel.SetActive(false);
        Time.timeScale = 1f;

        if (currentIndex >= 0)
        {
            ConfirmSelection();
        }
    }
    private void UpdateSelection()
    {
        Vector2 lookInput = inputHandler.Look;

        virtualCursor += lookInput * cursorSpeed * Time.unscaledDeltaTime;

        if (virtualCursor.magnitude > selectorDistance)
        {
            virtualCursor = virtualCursor.normalized * selectorDistance;
        }

        if (virtualCursor.magnitude < deadzone)
        {
            currentIndex = -1;
            selector.anchoredPosition = Vector2.zero;
            ResetPreview();
            HighlightSlices();
            return;
        }

        wheelDirection = virtualCursor.normalized;

        float angle = Mathf.Atan2(wheelDirection.x, wheelDirection.y) * Mathf.Rad2Deg;

        if (angle < 0) angle += 360f;

        float sliceSize = 360f / moduleTypes.Length;

        float adjustedAngle = (angle + (sliceSize / 2f)) % 360f;

        currentIndex = Mathf.FloorToInt(adjustedAngle / sliceSize);

        currentSelectorPosition = Vector2.Lerp(currentSelectorPosition, virtualCursor, Time.unscaledDeltaTime * selectorSmoothSpeed);
        selector.anchoredPosition = currentSelectorPosition;

        selector.rotation = Quaternion.Euler(0f, 0f, -angle);

        UpdatePreview(currentIndex);
        HighlightSlices();
    }

    private void HighlightSlices()
    {
        for (int i = 0; i < sliceImages.Length; i++)
        {
            bool selected = (i == currentIndex);

            Color targetColor = selected ? Color.white : Color.gray;
            Vector3 targetScale = selected ? Vector3.one * 1.1f : Vector3.one;

            sliceImages[i].color = Color.Lerp(sliceImages[i].color, targetColor, Time.unscaledDeltaTime * 12f);
            sliceImages[i].transform.localScale = Vector3.Lerp(sliceImages[i].transform.localScale, targetScale, Time.unscaledDeltaTime * 12f);
        }
    }

    private void UpdatePreview(int index)
    {
        if (index < 0 || index >= moduleTypes.Length) return;

        if (previewText != null) previewText.text = moduleNames[index];

        if (previewImage != null)
        {
            previewImage.sprite = moduleIcons[index];
            previewImage.enabled = true;
        }
    }

    private void ResetPreview()
    {
        if (previewText != null) previewText.text = "";
        if (previewImage != null)
        {
            previewImage.sprite = null;
            previewImage.enabled = false;
        }
    }

    private void ConfirmSelection()
    {
        if (bitManager == null || currentIndex < 0 || currentIndex >= moduleTypes.Length) return;

        bitManager.SwitchModule(moduleTypes[currentIndex]);

        if (skillSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(skillSound, Camera.main.transform.position);
        }
    }
}

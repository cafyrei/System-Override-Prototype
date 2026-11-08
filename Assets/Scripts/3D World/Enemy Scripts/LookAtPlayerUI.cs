using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    private Transform target;
    private Camera mainCamera;
    private RectTransform rectTransform;
    private InteractInterface interactScript;
    private GameObject promptInstance;
    private bool wasVisible;

    [Header("Prompt Settings")]
    [SerializeField] private float distanceThreshold = 5f;
    [SerializeField] private float lerpSpeed = 5f;
    [SerializeField] private Vector3 promptSize = new(0.03f, 0.03f, 0.03f);
    [SerializeField] private GameObject promptPrefab;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;
    }

    private void Start()
    {
        var player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
            target = player.transform;

        interactScript = GetComponentInParent<InteractInterface>();
    }

    private void LateUpdate()
    {
        if (rectTransform == null || mainCamera == null || target == null)
            return;

        bool hasInteracted = interactScript != null && interactScript.hasInteractedWith;
        Debug.Log(interactScript);
        bool shouldShow = !hasInteracted &&
                          Vector3.Distance(target.position, transform.position) < distanceThreshold;

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            shouldShow ? promptSize : Vector3.zero,
            lerpSpeed * Time.deltaTime);

        if (shouldShow)
        {
            Vector3 direction = transform.position - mainCamera.transform.position;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direction);
        }

        // Spawn or remove the extra prompt only when visibility changes.
        if (shouldShow != wasVisible)
        {
            if (shouldShow && promptPrefab != null)
                promptInstance = Instantiate(promptPrefab, transform.position, transform.rotation);
            else if (promptInstance != null)
                Destroy(promptInstance);

            wasVisible = shouldShow;
        }
    }

    private void OnDestroy()
    {
        if (promptInstance != null)
            Destroy(promptInstance);
    }
}
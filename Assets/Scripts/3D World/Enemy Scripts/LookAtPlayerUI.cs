using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    Transform target;
    Camera mainCamera;
    RectTransform rectTransform;
    InteractInterface interactScript;

    [Header("Prompt Settings")]
    [SerializeField] private float distanceThreshold = 5f;
    [SerializeField] private float lerpSpeed = 5f;
    [SerializeField] private Vector3 promptSize = new Vector3(0.03f, 0.03f, 0.03f);
    [SerializeField] private GameObject promptPrefab;
    private bool isPromptActive = false;

    private GameObject promptInstance;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;
    }

    void Start()
    {
        target = FindAnyObjectByType<PlayerMovement>().transform;
        interactScript = GetComponentInParent<InteractInterface>();
    }

    void LateUpdate()
    {
        if (rectTransform == null || mainCamera == null || target == null || promptPrefab == null) 
            return;

        if (interactScript != null &&
            interactScript.hasInteractedWith &&
            rectTransform.localScale == Vector3.zero)
            return;

        float distance = Vector3.Distance(target.position, transform.position);

        if (distance < distanceThreshold)
        {
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                promptSize,
                lerpSpeed * Time.deltaTime);

            Vector3 direction = transform.position - mainCamera.transform.position;
            transform.rotation = Quaternion.LookRotation(direction);

        if (isPromptActive) return;
        if (!promptInstance)
        {
            promptInstance = Instantiate(promptPrefab, transform.position, transform.rotation);
            isPromptActive = true;
        }
            
        }
        else
        {
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                Vector3.zero,
                lerpSpeed * Time.deltaTime);

                if (promptInstance)
            {
                Destroy(promptInstance);
                isPromptActive = false;
            }
        }
    }
}
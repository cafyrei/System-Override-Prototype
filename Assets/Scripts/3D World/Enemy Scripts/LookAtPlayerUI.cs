using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    Transform target;
    Camera mainCamera;

    float distanceThreshold = 5f;
    float lerpSpeed = 5f;
    Vector3 promptSize = new Vector3(0.01f, 0.01f, 0.01f);

    RectTransform rectTransform;

    InteractInterface interactScript;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;
    }

    void Start()
    {
        target = FindAnyObjectByType<PlayerMovement>().transform;

        mainCamera = Camera.main;

        interactScript = GetComponentInParent<InteractInterface>();
    }

    void LateUpdate()
    {
        if (rectTransform == null || mainCamera == null || target == null)
            return;

        if (interactScript != null && interactScript.hasInteractedWith &&
            rectTransform.localScale == Vector3.zero)
            return;

        float distance = Vector3.Distance(target.position, transform.position);

        if (distance < distanceThreshold)
        {
            // SoundManager.PlaySound(SoundType.INTERACT_PROMPT, 0.05f);
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                promptSize,
                lerpSpeed * Time.deltaTime
            );

            Vector3 direction = transform.position - mainCamera.transform.position;
            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale,
                Vector3.zero,
                lerpSpeed * Time.deltaTime
            );
        }
    }
}
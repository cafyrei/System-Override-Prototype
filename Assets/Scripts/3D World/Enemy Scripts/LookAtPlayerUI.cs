using Unity.VisualScripting;
using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    Transform target;
    private Camera mainCamera;

    float distanceThreshold = 5f;
    float lerpSpeed = 5f;
    Vector3 promptSize = new Vector3(0.01f, 0.01f, 0.01f);

    private RectTransform rectTransform;

    [Header("Parent Script")]
    [SerializeField] MonoBehaviour initialScript;
    InteractInterface interactScript;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (mainCamera == null)
            mainCamera = Camera.main;

    }

    void Start()
    {
        target = FindAnyObjectByType<PlayerMovement>().transform;
        mainCamera = FindAnyObjectByType<PlayerMovement>().GetComponentInChildren<Camera>();
    
        interactScript = initialScript as InteractInterface;
    }

    void LateUpdate()
    {
        if (interactScript.hasInteractedWith && rectTransform.localScale == Vector3.zero) return; 
        if (target == null || mainCamera == null) return;

        float distance = Vector3.Distance(target.position, transform.position);
        if (distance < distanceThreshold)
        {
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, promptSize, lerpSpeed * Time.deltaTime);

            Vector3 direction = transform.position - mainCamera.transform.position;
            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, Vector3.zero, lerpSpeed *  Time.deltaTime);
        }
    }
}
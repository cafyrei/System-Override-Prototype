using Unity.Cinemachine;
using UnityEngine;

public class TPSCameraController : MonoBehaviour
{
    [SerializeField] float zoomSpeed = 2f;
    [SerializeField] float zoomLerpSpeed = 10f;
    [SerializeField] float minDistance = 3f;
    [SerializeField] float maxDistance = 5f;

    PlayerInputHandler input;
    CinemachineCamera camera;
    CinemachineOrbitalFollow orbitalFollow;
    Vector2 scrollDelta;
    float targetZoom;
    float currentZoom;
    void Start()
    {
        input = FindAnyObjectByType<PlayerInputHandler>();
        Cursor.lockState = CursorLockMode.Locked;
        camera = GetComponent<CinemachineCamera>();
        orbitalFollow = GetComponent<CinemachineOrbitalFollow>();

        targetZoom = currentZoom = orbitalFollow.Radius;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log($"MouseZoom: {input.Zoom}");
        if (input.Zoom.y != 0)
        {
            if (orbitalFollow != null)
            {
                targetZoom = Mathf.Clamp(orbitalFollow.Radius - input.Zoom.y * zoomSpeed, minDistance, maxDistance);
                input.Zoom = Vector2.zero;
            }
        }

        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * zoomLerpSpeed);
        orbitalFollow.Radius = currentZoom;
    }


}

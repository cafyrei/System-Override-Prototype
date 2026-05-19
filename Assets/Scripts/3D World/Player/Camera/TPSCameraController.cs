using Unity.Cinemachine;
using UnityEngine;

public class TPSCameraController : MonoBehaviour
{
    [SerializeField] float zoomSpeed = 2f;
    [SerializeField] float zoomLerpSpeed = 10f;
    [SerializeField] float minDistance = 3f;
    [SerializeField] float maxDistance = 5f;

    PlayerInputHandler input;
    CinemachineOrbitalFollow orbitalFollow;
    float targetZoom;
    float currentZoom;
    void Start()
    {
        input = FindAnyObjectByType<PlayerInputHandler>();
        Cursor.lockState = CursorLockMode.Locked;
        orbitalFollow = GetComponent<CinemachineOrbitalFollow>();

        targetZoom = currentZoom = orbitalFollow.Radius;
    }

    // Update is called once per frame
    void Update()
    {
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

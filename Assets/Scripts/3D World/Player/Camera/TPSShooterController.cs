using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class TPSShooterController : MonoBehaviour
{
    [SerializeField] Transform yawTarget;
    [SerializeField] Transform pitchTarget;
    [SerializeField] PlayerInputHandler input;
    [SerializeField] float mouseSensitivity;
    [SerializeField] float sensitivity;
    [SerializeField] float pitchMin = -40f;
    [SerializeField] float pitchMax = 80f;
    [SerializeField] CinemachineThirdPersonFollow aimCam;

    float yaw;
    float pitch;
    float targetCameraSide;

    void Awake()
    {
        aimCam = GetComponent<CinemachineThirdPersonFollow>();
        targetCameraSide = aimCam.CameraSide;
    }
    void Start()
    {
        Vector3 angles = yawTarget.rotation.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 look = input.Look;
        if (Mouse.current != null && Mouse.current.delta.IsActuated())
        {
            look *= mouseSensitivity;
        }

        yaw += look.x * sensitivity;
        pitch += look.y * sensitivity;
    }
}

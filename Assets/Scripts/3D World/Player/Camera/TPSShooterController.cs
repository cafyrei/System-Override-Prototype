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

        yaw += 1f * (look.x * sensitivity);
        pitch += 1f * (look.y * sensitivity);

        yawTarget.rotation = Quaternion.Euler(0f, yaw, 0f);
        pitchTarget.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        aimCam.CameraSide = Mathf.Lerp(aimCam.CameraSide, targetCameraSide, Time.deltaTime);
    }

    public void SetYawPitchFromCameraForward (Transform cameraTransform)
    {
        Vector3 flatForward = cameraTransform.forward;
        flatForward.y = 0;

        if (flatForward.sqrMagnitude < 0.001f)
        {
            return;
        }

        yaw = Quaternion.LookRotation(flatForward).eulerAngles.y;

        yawTarget.rotation = Quaternion.Euler(0f, yaw, 0f);
        pitchTarget.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }
}

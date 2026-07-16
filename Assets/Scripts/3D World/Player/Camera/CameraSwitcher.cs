using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] CinemachineCamera freelookCam;
    [SerializeField] CinemachineCamera aimCam;
    [SerializeField] CinemachineInputAxisController inputAxisController;
    [SerializeField] Camera mainCamera;
    [SerializeField] PlayerMovement player;
    [SerializeField] GameObject crosshair;
    [SerializeField] PlayerInputHandler input;

    Transform yawTarget;
    Transform pitchTarget;
    TPSShooterController tPSShooterController;
    public bool isAiming;

    private int lastPriority;

    void Start()
    {
        tPSShooterController = aimCam.GetComponent<TPSShooterController>();
        inputAxisController = freelookCam.GetComponent<CinemachineInputAxisController>();
        crosshair.SetActive(false);


        freelookCam.Priority = 2;
    }


    void Update()
    {

        if (input.AimHeld && !isAiming && player.canAim)
        {
            EnterAimMode();
        }
        else if (!input.AimHeld && isAiming)
        {
            ExitAimMode();
        }
    }

    void EnterAimMode()
    {
        isAiming = true;

        SnapAimCameraToPlayerForward();

        aimCam.Priority = 2;
        freelookCam.Priority = 1;
        inputAxisController.enabled = false;
        crosshair.SetActive(true);
    }

    void ExitAimMode()
    {
        isAiming = false;

        SnapFreeLookBehindPlayer();

        aimCam.Priority = 1;
        freelookCam.Priority = 2;
        inputAxisController.enabled = true;
        crosshair.SetActive(false);
    }

    void SnapAimCameraToPlayerForward()
    {
        tPSShooterController.SetYawPitchFromCameraForward(freelookCam.transform);
    }

    void SnapFreeLookBehindPlayer()
    {
        CinemachineOrbitalFollow orbitalFollow = freelookCam.GetComponent<CinemachineOrbitalFollow>();
        Vector3 forward = aimCam.transform.forward;
        float angle = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        orbitalFollow.HorizontalAxis.Value = angle;
    }

    public void SetCameraControl(bool state)
    {
        inputAxisController.enabled = state;

        // Disable aim controller
        if (tPSShooterController != null)
            tPSShooterController.enabled = state;

        if (!state && isAiming)
        {
            ExitAimMode();
        }
    }
}

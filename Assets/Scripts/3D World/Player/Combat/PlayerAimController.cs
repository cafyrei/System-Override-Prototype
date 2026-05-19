using System.Collections;
using UnityEngine;

public class PlayerAimController : MonoBehaviour
{
    PlayerInputHandler input;

    [SerializeField] GameObject mainCamera;
    [SerializeField] GameObject aimCamera;

    public bool isAiming;
    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
        DefaultCamera();
    }

    void Update()
    {
        if (input.AimHeld && !isAiming)
        {
            isAiming = true;
            AimCamera();
        }
        else if (!input.AimHeld && isAiming)
        {
            isAiming = false;
            DefaultCamera();
        }
    }

    public void DefaultCamera()
    {
        mainCamera.SetActive(true);
        aimCamera.SetActive(false);
    }

    public void AimCamera()
    {
        mainCamera.SetActive(false);
        aimCamera.SetActive(true);
    }
}

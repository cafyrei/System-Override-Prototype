using Unity.Cinemachine;
using UnityEngine;

public class WorldCrosshairController : MonoBehaviour
{
    [SerializeField] GameObject crosshair;
    [SerializeField] CinemachineCamera aimCamera;

    void Start()
    {
        crosshair.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (aimCamera.Priority == 2)
        {
            crosshair.SetActive(true);
        }
        else
        {
            crosshair.SetActive(false);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class FinalMachine : MonoBehaviour
{
    [SerializeField] GameObject[] lights;
    [SerializeField] private DirectionalDoor gateDoor;
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private HashSet<GameObject> activatedLights = new HashSet<GameObject>();
    private bool activated;

    public void LightTurnedGreen(GameObject light)
    {
        if (activated) return;

        activatedLights.Add(light);

        if (activatedLights.Count >= lights.Length)
        {
            activated = true;
            ActivateFinalMachine();
        }
    }

    void ActivateFinalMachine()
    {
        Debug.Log("All lights are green. Final machine activated.");
        StartCoroutine(WaitForCameraSwitch());
    }

    IEnumerator WaitForCameraSwitch()
    {
        cinemachineCamera.Priority = 50;
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        player.SetMovementState(false);

        yield return new WaitForSeconds(1f);

        gateDoor.Open();
        ObjectiveManager.Instance.NextObjective();

        yield return new WaitForSeconds(1f);

        cinemachineCamera.Priority = 0;
        player.SetMovementState(true);
    }
}
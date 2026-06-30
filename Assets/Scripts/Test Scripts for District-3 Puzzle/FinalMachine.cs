using System.Collections.Generic;
using UnityEngine;

public class FinalMachine : MonoBehaviour
{
    [SerializeField] GameObject[] lights;
    [SerializeField] private DirectionalDoor gateDoor;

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

        gateDoor.Open();
    }
}
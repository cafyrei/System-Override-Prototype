using System.Collections.Generic;
using UnityEngine;

public class DataCorePlacement : MonoBehaviour
{
    [SerializeField] private string requiredCoreID;
    [SerializeField] private PowerUI powerUI;

    private HashSet<DataCore> coresInside = new();

    private void OnTriggerEnter(Collider other)
    {
        DataCore core = other.GetComponent<DataCore>();

        if (core == null) return;
        if (core.CoreID != requiredCoreID) return;

        if (coresInside.Add(core))
        {
            ObjectiveManager.Instance.AddDataCoreProgress(1);
            powerUI.AddPower(core.Value);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        DataCore core = other.GetComponent<DataCore>();

        if (core == null) return;

        if (coresInside.Remove(core))
        {
            ObjectiveManager.Instance.AddDataCoreProgress(-1);
            powerUI.AddPower(-core.Value);
        }
    }
}
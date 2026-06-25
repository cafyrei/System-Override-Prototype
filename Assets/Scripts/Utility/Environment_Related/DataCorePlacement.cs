using UnityEngine;

public class DataCorePlacement : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string requiredCoreID;
    [SerializeField] private bool isFilled;

    private void OnTriggerEnter(Collider other)
    {
        if (isFilled) return;

        DataCore core = other.GetComponent<DataCore>();

        if (core != null && core.CoreID == requiredCoreID)
        {
            isFilled = true;

            core.transform.position = transform.position;
            core.transform.rotation = transform.rotation;

            Debug.Log("Correct Data Core inserted!");

        }
    }
}
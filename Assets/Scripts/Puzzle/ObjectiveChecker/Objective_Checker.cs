using UnityEngine;

public class Objective_Checker : MonoBehaviour
{
    [SerializeField] MonoBehaviour building;
    [SerializeField] int index;

    void Start()
    {
        building.enabled = false;
    }

    void Update()
    {
        building.enabled = ObjectiveManager.Instance.CheckObjective(index);
    }
}

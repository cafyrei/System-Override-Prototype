using UnityEngine;

public class Objective_Checker : MonoBehaviour
{
    [SerializeField] GameObject building;
    [SerializeField] int index;

    void Start()
    {
        building.SetActive(false);
    }

    void Update()
    {
        building.SetActive(ObjectiveManager.Instance.CheckObjective(index));
    }
}

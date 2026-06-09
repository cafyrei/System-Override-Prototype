using UnityEngine;

public class Objective_Checker : MonoBehaviour
{
    public enum ObjectiveType
    {
        Gate,
        Relay
    }

    [Header("Configuration")]
    [SerializeField] private ObjectiveType type;
    [SerializeField] int index;
    [SerializeField] MonoBehaviour building;

    [Header("UI Panels (Relay Only)")]
    [SerializeField] GameObject warningPanel;
    [SerializeField] GameObject interactPanel;
    [SerializeField] GameObject successPanel;

    private bool objectiveCompleted = false;

    void Start()
    {
        if (building != null) building.enabled = false;

        if (type == ObjectiveType.Relay)
        {
            if (warningPanel != null) warningPanel.SetActive(true);
            if (interactPanel != null) interactPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (objectiveCompleted) return;

        if (!ObjectiveManager.Instance.CheckObjective(index))
            return;

        objectiveCompleted = true;

        if (building != null)
        {
            building.enabled = true;
        }

        switch (type)
        {
            case ObjectiveType.Gate:
                break;

            case ObjectiveType.Relay:
            
                if (warningPanel != null) warningPanel.SetActive(false);
                if (interactPanel != null) interactPanel.SetActive(true);

                break;
        }
        
    }
}

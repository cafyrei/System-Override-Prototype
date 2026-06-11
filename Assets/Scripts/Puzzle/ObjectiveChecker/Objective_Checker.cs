using Unity.VectorGraphics;
using UnityEngine;

public class Objective_Checker : MonoBehaviour
{
    // =====================
    // WASTED HOUR: 2 Hours
    // =====================
    public enum ObjectiveType
    {
        Gate,
        Relay
    }

    [Header("Configuration")]
    [SerializeField] private ObjectiveType type;
    [SerializeField] private int index;
    [SerializeField] private Behaviour building;

    [Header("UI Panels (Relay Only)")]
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private GameObject successPanel;

    [Header("Gate Mark (Gate Only)")]
    [SerializeField] private GameObject markingObject;

    private int lastKnownIndex = -1;

    private void OnEnable()
    {
        ObjectiveManager.OnObjectiveChanged += HandleObjectiveChanged;
    }

    private void OnDisable()
    {
        ObjectiveManager.OnObjectiveChanged -= HandleObjectiveChanged;
    }

    private void Start()
    {
        if (building != null)
            building.enabled = false;
    }

    private void HandleObjectiveChanged(ObjectiveData obj)
    {
        if (type == ObjectiveType.Relay)
            UpdateRelay();
        else
            UpdateState();
    }

    private void UpdateState()
    {
        if (ObjectiveManager.Instance == null)
            return;

        bool isCurrent = ObjectiveManager.Instance.CheckObjective(index);

        switch (type)
        {
            case ObjectiveType.Gate:
                UpdateGate(isCurrent);
                break;

            case ObjectiveType.Relay:
                UpdateRelay();
                break;
        }
    }

    void Update()
    {
        Debug.Log($"Current Index: {ObjectiveManager.Instance.CurrentIndex}");
    }


    private void UpdateGate(bool isCurrent)
    {
        if (building != null)
            building.enabled = isCurrent;

        if (markingObject != null)
            markingObject.SetActive(isCurrent);
    }

    private void UpdateRelay()
    {
        int currentIndex = ObjectiveManager.Instance.CurrentIndex;

        if (currentIndex == lastKnownIndex)
            return;

        lastKnownIndex = currentIndex;

        if (warningPanel != null) warningPanel.SetActive(false);
        if (interactPanel != null) interactPanel.SetActive(false);
        if (successPanel != null) successPanel.SetActive(false);

        Debug.Log("Call UpdateRelay");

        if (index < currentIndex)
        {
            Debug.Log("1st IF");
            if (successPanel != null) successPanel.SetActive(true);
            // if (warningPanel != null) Destroy(warningPanel);
            if (building != null) building.enabled = false;
        }
        else if (index == currentIndex)
        {
            Debug.Log("2nd IF");
            if (interactPanel != null) interactPanel.SetActive(true);
            if (building != null) building.enabled = true;
        }
        else
        {
            Debug.Log("3rd IF");
            if (warningPanel != null) warningPanel.SetActive(true);
            if (building != null) building.enabled = false;
        }
    }
}
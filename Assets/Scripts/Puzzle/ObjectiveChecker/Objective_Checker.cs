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
    [SerializeField] private int index;
    [SerializeField] private MonoBehaviour building;
    [SerializeField] private ObjectiveMarker objMarker;

    [Header("UI Panels (Relay Only)")]
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private GameObject interactPanel;
    [SerializeField] private GameObject successPanel;
    [SerializeField] private GameObject workingIcon;
    [SerializeField] private GameObject worldIcon;
    [SerializeField] private GameObject minimapIcon;
    [SerializeField] private Animator relayAnimator;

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

        if (relayAnimator != null)
            relayAnimator.SetBool("Working", true);

        UpdateState();
    }

    private void HandleObjectiveChanged(ObjectiveData obj)
    {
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
                UpdateRelay(isCurrent);
                break;
        }
    }

    private void UpdateGate(bool isCurrent)
    {
        if (building != null)
            building.enabled = isCurrent;

        if (markingObject != null)
            markingObject.SetActive(isCurrent);

        if (objMarker == null || markingObject == null)
            return;

        if (isCurrent)
        {
            objMarker.SetTarget(markingObject.transform);
        }
        else
        {
            objMarker.ClearTargetIfCurrent(markingObject.transform);
        }
    }

    private void UpdateRelay(bool isCurrent)
    {
        int currentIndex = ObjectiveManager.Instance.CurrentIndex;

        if (currentIndex == lastKnownIndex)
            return;

        lastKnownIndex = currentIndex;

        if (warningPanel != null) warningPanel.SetActive(false);
        if (interactPanel != null) interactPanel.SetActive(false);
        if (successPanel != null) successPanel.SetActive(false);

        if (index < currentIndex)
        {
            if (successPanel != null) successPanel.SetActive(true);
            if (workingIcon != null) workingIcon.SetActive(true);
            if (worldIcon != null) worldIcon.SetActive(false);
            if (minimapIcon != null) minimapIcon.SetActive(false);
            if (relayAnimator != null) relayAnimator.SetBool("Working", false);
            if (building != null) building.enabled = false;

            ClearRelayMarkerIfCurrent();
        }
        else if (isCurrent)
        {
            if (interactPanel != null) interactPanel.SetActive(true);
            if (building != null) building.enabled = true;

            if (objMarker != null && building != null)
            {
                objMarker.SetTarget(building.transform);
            }
        }
        else
        {
            if (warningPanel != null) warningPanel.SetActive(true);
            if (building != null) building.enabled = false;

            ClearRelayMarkerIfCurrent();
        }
    }

    private void ClearRelayMarkerIfCurrent()
    {
        if (objMarker != null && building != null)
        {
            objMarker.ClearTargetIfCurrent(building.transform);
        }
    }
}
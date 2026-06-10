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
        HackGameManager.OnMinigameWon += HandleMinigameVictory;
    }

    private void OnDisable()
    {
        ObjectiveManager.OnObjectiveChanged -= HandleObjectiveChanged;
        HackGameManager.OnMinigameWon -= HandleMinigameVictory;
    }

    private void HandleMinigameVictory()
    {
        if (type == ObjectiveType.Relay && ObjectiveManager.Instance.CheckObjective(index))
        {
            CompleteRelay();
        }
    }

    private void Start()
    {
        if (building != null)
            building.enabled = false;

        UpdateState(); // force initial sync
    }

    private void HandleObjectiveChanged(ObjectiveData currentObjective)
    {
        UpdateState();
    }

    private void UpdateState()
    {
        if (ObjectiveManager.Instance == null)
            return;

        bool isCurrentObjective = ObjectiveManager.Instance.CheckObjective(index);

        switch (type)
        {
            case ObjectiveType.Gate:
                UpdateGate(isCurrentObjective);
                break;

            case ObjectiveType.Relay:
                UpdateRelay();
                break;
        }
    }

    private void UpdateGate(bool isCurrentObjective)
    {
        if (building != null)
            building.enabled = isCurrentObjective;

        if (markingObject != null)
            markingObject.SetActive(isCurrentObjective);
    }

    // Wasted Hours: 6 Hours and 30mins

    private void UpdateRelay()
    {
        int currentIndex = ObjectiveManager.Instance.CurrentIndex;

        if (currentIndex == lastKnownIndex)
            return;

        lastKnownIndex = currentIndex;

        // 2. Turn off all panels first to clear previous states safely
        if (warningPanel != null) warningPanel.SetActive(false);
        if (interactPanel != null) interactPanel.SetActive(false);
        if (successPanel != null) successPanel.SetActive(false);

        // 3. Determine state strictly based on index progression
        if (index < currentIndex) // 1 < 0
        {
            // Past objective
            if (successPanel != null) successPanel.SetActive(true);
            if (building != null) building.enabled = false;
            Debug.Log($"{gameObject.name} | Success");

        }
        else if (index == currentIndex) // 1 == 1
        {
            // Current active objective
            if (interactPanel != null) interactPanel.SetActive(true);
            if (building != null) building.enabled = true;
        }
        else // 1 < 2
        {
            // Future objective

            Debug.Log($"{gameObject.name} | index={index} | current={currentIndex}");

            Debug.Log("Else hit");
            if (warningPanel != null) warningPanel.SetActive(true);
            if (building != null) building.enabled = false;
        }
    }


    public void CompleteRelay()
    {
        if (type != ObjectiveType.Relay)
            return;

        if (ObjectiveManager.Instance == null)
            return;

        if (!ObjectiveManager.Instance.CheckObjective(index))
            return;

        ObjectiveManager.Instance.NextObjective();
    }
}
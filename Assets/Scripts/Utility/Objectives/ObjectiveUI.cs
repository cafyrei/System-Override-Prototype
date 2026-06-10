using TMPro;
using UnityEngine;

public class ObjectiveUI : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI objectiveNameText;
    [SerializeField] public TextMeshProUGUI objectiveDescriptionText;

    private void OnEnable()
    {
        ObjectiveManager.OnObjectiveChanged += UpdateUI;

        if (ObjectiveManager.Instance != null)
        {
            UpdateUI(ObjectiveManager.Instance.CurrentObjective);
        }
    }

    private void OnDisable()
    {
        ObjectiveManager.OnObjectiveChanged -= UpdateUI;
    }

    private void UpdateUI(ObjectiveData objective)
    {
        if (objective == null)
        {
            objectiveNameText.text = "No Active Objective";
            objectiveDescriptionText.text = "";
            return;
        }

        objectiveNameText.text = objective.objectiveName;
        string description = objective.objectiveDescription;

        if (objective.targetProgress > 0)
        {
            description += $"\n\nPROGRESS: {objective.currentProgress}/{objective.targetProgress}";
        }

        objectiveDescriptionText.text = description;
    }
}
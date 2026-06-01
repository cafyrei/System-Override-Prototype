using TMPro;
using UnityEngine;

public class ObjectiveUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI objectiveNameText;
    [SerializeField] private TextMeshProUGUI objectiveDescriptionText;

    private void OnEnable()
    {
        ObjectiveManager.OnObjectiveChanged += UpdateUI;
    }

    private void OnDisable()
    {
        ObjectiveManager.OnObjectiveChanged -= UpdateUI;
    }

    private void Start()
    {
        if (ObjectiveManager.Instance != null)
        {
            UpdateUI(ObjectiveManager.Instance.CurrentObjective);
        }
    }

    private void UpdateUI(ObjectiveData objective)
    {
        if (objective == null) return;

        objectiveNameText.text = objective.objectiveName;

        string description = objective.objectiveDescription;

        if (objective.targetProgress > 0)
        {
            description += $"\n\nPROGRESS: {objective.currentProgress}/{objective.targetProgress}";
        }

        objectiveDescriptionText.text = description;
    }
}
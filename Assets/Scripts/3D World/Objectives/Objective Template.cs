using UnityEngine;
using TMPro;

public class ObjectiveTemplate : MonoBehaviour
{
    [Header("Objective Details")]
    [SerializeField] public bool isActive;
    [SerializeField] public string objectiveName;
    [SerializeField] public string[] objectives;
    [SerializeField] public string objectiveDescription;

    bool[] completedObjectives;

    [Header("Text Mesh Pro Components")]
    [SerializeField] TextMeshProUGUI objectiveNameText;
    [SerializeField] TextMeshProUGUI objectivesText;

    [SerializeField] bool isDone;

    private void Start() {
        objectiveNameText.text = objectiveName;

        completedObjectives = new bool[objectives.Length];

        UpdateObjectivesUI();
    }

    void UpdateObjectivesUI()
    {
        objectivesText.text = "";
        
        for (int i = 0; i < objectives.Length; i++)
        {
            if (completedObjectives[i])
            {
                objectivesText.text += $"<s>{objectives[i]}</s>\n";
            }
            else
            {
                objectivesText.text += objectives[i] + "\n";
            }
        }

    }

    public void CompleteObjective(int index)
    {
        if (index < 0 || index >= objectives.Length) { return; }

        completedObjectives[index] = true;

        UpdateObjectivesUI();
    }
}

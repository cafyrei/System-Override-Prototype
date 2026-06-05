using UnityEngine;
using System;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;
    public static event Action<ObjectiveData> OnObjectiveChanged;

    [SerializeField] private ObjectiveData[] objectives;

    private int currentIndex = 0;

    public ObjectiveData CurrentObjective =>
        objectives.Length > 0 ? objectives[currentIndex] : null;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (CurrentObjective != null)
        {
            OnObjectiveChanged?.Invoke(CurrentObjective);
        }
    }

    public void NextObjective()
    {
        if (currentIndex >= objectives.Length - 1)
            return;

        currentIndex++;

        OnObjectiveChanged?.Invoke(CurrentObjective);

        Debug.Log($"Current Objective: {CurrentObjective.objectiveName}");
    }

    public void SetObjective(int index)
    {
        if (index < 0 || index >= objectives.Length)
            return;

        currentIndex = index;

        OnObjectiveChanged?.Invoke(CurrentObjective);
    }

    public bool CheckObjective(int index) => index == currentIndex;

    public void AddProgress(int amount)
    {
        ObjectiveData objective = CurrentObjective;

        if (objective.objectiveType != ObjectiveType.ShootTarget && objective.objectiveType != ObjectiveType.CollectItem)
            return;

        objective.currentProgress += amount;

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
        {
            NextObjective();
        }
    }
}
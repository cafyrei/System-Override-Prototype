using UnityEngine;
using System;
using System.Collections.Generic;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private DistrictProgress districtProgress;
    [SerializeField] public ObjectiveData[] objectives;
    public static ObjectiveManager Instance;
    public static event Action<ObjectiveData> OnObjectiveChanged;
    public int tipsCollected;
    public int boothsAnswered;

    public int CurrentIndex { get; set; } = 0;

    public GameObject enemyGroup;
    public bool IsTransitioning;
    private HashSet<GameObject> activatedGroups = new();


    public ObjectiveData CurrentObjective =>
        (objectives != null && objectives.Length > 0 && CurrentIndex < objectives.Length)
        ? objectives[CurrentIndex]
        : null;

    private void Awake()
    {
        Instance = this;

        foreach (var obj in objectives)
        {
            if (obj == null) continue;

            obj.currentProgress = 0;

            if (obj.enemyGroup != null)
                obj.enemyGroup.SetActive(false);
        }
    }

    private void Start()
    {
        tipsCollected = 0;
        boothsAnswered = 0;

        districtProgress = FindAnyObjectByType<DistrictProgress>();
        NotifyObjectiveChanged();
    }

    public void NextObjective()
    {
        if (objectives == null || objectives.Length == 0)
            return;

        if (CurrentIndex >= objectives.Length - 1)
            return;

        CurrentIndex++;

        NotifyObjectiveChanged();
    }

    public void SetObjective(int index)
    {
        if (objectives == null || objectives.Length == 0)
            return;

        if (index < 0 || index >= objectives.Length)
            return;

        CurrentIndex = index;

        NotifyObjectiveChanged();
    }

    public bool CheckObjective(int index)
    {
        return index == CurrentIndex;
    }

    public void AddProgress(int amount)
    {
        ObjectiveData objective = CurrentObjective;

        if (objective == null)
            return;

        if (objective.objectiveType != ObjectiveType.ShootTarget)
            return;

        if (objective.currentProgress >= objective.targetProgress)
            return;

        objective.currentProgress += amount;

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
        {
            NextObjective();
        }
    }

    private void NotifyObjectiveChanged()
    {
        if (CurrentObjective == null)
            return;

        HideAllObjectivePanels();

        OnObjectiveChanged?.Invoke(CurrentObjective);

        if (CurrentObjective.objectiveType == ObjectiveType.CollectTips) AddCollectProgress(0);
        if (CurrentObjective.objectiveType == ObjectiveType.PhoneBooths) AddPhoneBoothProgress(0);

        if (districtProgress != null)
        {
            districtProgress.AddIntegrityProgress();
        }

        ActivateObjectiveContent(CurrentObjective);

        SoundManager.PlaySound(SoundType.OBJECTIVE_CHANGE);

        if (CurrentObjective.hasCutscene)
            CutsceneManager.Instance?.PlayCutscene(CurrentObjective);

    }

    public void HideAllObjectivePanels()
    {
        foreach (var obj in objectives)
        {
            if (obj != null && obj.objectivePanel != null)
            {
                obj.objectivePanel.SetActive(false);
            }
        }
    }

    private void ActivateObjectiveContent(ObjectiveData obj)
    {
        if (obj.enemyGroup == null)
            return;

        if (activatedGroups.Add(obj.enemyGroup))
        {
            obj.enemyGroup.SetActive(true);
        }
    }

    public void AddEnemyProgress(int amount)
    {
        ObjectiveData objective = CurrentObjective;

        if (objective == null)
            return;

        if (objective.objectiveType != ObjectiveType.KillEnemy) return;

        if (objective.currentProgress >= objective.targetProgress)
            return;

        objective.currentProgress += amount;

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
        {
            NextObjective();
        }
    }

    public void AddCollectProgress(int amount)
    {
        tipsCollected += amount;
        ObjectiveData objective = CurrentObjective;

        if (objective == null)
            return;

        if (objective.objectiveType != ObjectiveType.CollectTips) return;

        if (objective.currentProgress >= objective.targetProgress)
            return;

        objective.currentProgress = tipsCollected;
        
        if (objective.currentProgress > objective.targetProgress)
        {
            objective.currentProgress = objective.targetProgress;
        }

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
        {
            NextObjective();
        }
    }

        public void AddPhoneBoothProgress(int amount)
    {
        boothsAnswered += amount;
        ObjectiveData objective = CurrentObjective;

        if (objective == null)
            return;

        if (objective.objectiveType != ObjectiveType.PhoneBooths) return;

        if (objective.currentProgress >= objective.targetProgress)
            return;

        objective.currentProgress = boothsAnswered;
        
        if (objective.currentProgress > objective.targetProgress)
        {
            objective.currentProgress = objective.targetProgress;
        }

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
        {
            NextObjective();
        }
    }

    public void AddDataCoreProgress(int amount)
    {
        ObjectiveData objective = CurrentObjective;

        if (objective == null)
            return;

        if (objective.objectiveType != ObjectiveType.PlaceDataCore)
            return;

        objective.currentProgress += amount;

        OnObjectiveChanged?.Invoke(objective);

        if (objective.currentProgress >= objective.targetProgress)
            NextObjective();
    }

}
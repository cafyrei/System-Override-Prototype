using UnityEngine;
using Unity.Cinemachine;

public enum ObjectiveType
{
    ReachLocation,
    ShootTarget,
    TalkToNPC,
    CollectItem
}

[System.Serializable]
public class ObjectiveData
{
    public string objectiveName;
    public string objectiveDescription;
    public ObjectiveType objectiveType;
    public int targetProgress;
    

    [HideInInspector]
    public bool hasCutscene;
    public Animator cutsceneAnimator;
    public CinemachineCamera cutsceneCamera;
    public int currentProgress;
}
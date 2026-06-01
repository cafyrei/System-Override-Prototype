using UnityEngine;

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
    [TextArea]
    public string objectiveDescription;

    public ObjectiveType objectiveType;

    public int targetProgress;
    
    [HideInInspector]
    public int currentProgress;
}
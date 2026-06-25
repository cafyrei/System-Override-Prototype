using UnityEngine;
using Unity.Cinemachine;

public enum ObjectiveType
{
    // To revise
    ReachLocation,
    ShootTarget,
    TalkToNPC,
    CollectItem,
    // New Objective Types
    KillEnemy,
    Override,
    CollectTips,
    PlaceDataCore,
    PhoneBooths

}

[System.Serializable]
public class ObjectiveData
{
    public string objectiveName;
    public string objectiveDescription;
    public ObjectiveType objectiveType;
    public int targetProgress;
    public bool hasCutscene;

    public Animator cutsceneAnimator;
    public GameObject cutscenePanel;
    public CinemachineCamera cutsceneCamera;
    public int currentProgress;
    public GameObject enemyGroup;


}
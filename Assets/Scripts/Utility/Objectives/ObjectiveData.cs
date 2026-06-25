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

    [Header("Cutscene")]
    public bool hasCutscene;
    public float delayBeforeShowingPanel = 2f;
    public float cutsceneDuration = 5f;
    public CinemachineCamera cutsceneCamera;
    public Animator cutsceneAnimator;
    public GameObject cutscenePanel;


    [Header("Objective")]
    public string objectiveName;
    public string objectiveDescription;
    public ObjectiveType objectiveType;
    public int targetProgress;
    public bool hasObjectivePanel;
    public GameObject objectivePanel;

    [Header("Groups")]
    public int currentProgress;
    public GameObject enemyGroup;


}
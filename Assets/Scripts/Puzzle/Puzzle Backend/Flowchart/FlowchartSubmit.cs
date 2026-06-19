using UnityEngine;

public class FlowchartSubmit : MonoBehaviour
{
    private FlowchartManager flowchartManager;
    private DynamicLineDrawer dynamicLineDrawer;
    private PlayerMovement playerMovement;
    private string buildingID => EnterBuilding.activeBuildingID;
    // FinalPuzzleChecker checker;

    void Start()
    {
        flowchartManager = FindAnyObjectByType<FlowchartManager>();
        dynamicLineDrawer = FindAnyObjectByType<DynamicLineDrawer>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        
        // checker = FindAnyObjectByType<FinalPuzzleChecker>();
    }

    public void OnSubmitClicked()
    {
        if (flowchartManager == null) return;
        bool isCorrect = flowchartManager.CheckAnswer();

        if (isCorrect)
        {
            if (!string.IsNullOrEmpty(PuzzleSession.doorToOpenID))
            {
                DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
            }

            if (!PuzzleStatus.ClearedPuzzles.Contains(buildingID))
            {
                PuzzleStatus.ClearedPuzzles.Add(buildingID);
            }

            // GameResultBus.Win();

            Debug.Log("Flowchart Completed!");
            SceneTransition transition = FindAnyObjectByType<SceneTransition>();

            if (transition != null)
            {
                transition.UnloadScene(gameObject.scene.name);
            }

        }
        else
        {
            Debug.Log("Try rearranging your flowchart paths.");
        }

        PuzzleSession.isFinalPuzzle = false;
    }

    public void OnResetClicked()
    {
        flowchartManager.ResetFlowchart();
    }

    
}
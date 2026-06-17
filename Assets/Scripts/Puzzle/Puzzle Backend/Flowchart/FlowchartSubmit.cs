using UnityEngine;

public class FlowchartSubmit : MonoBehaviour
{
    private FlowchartManager flowchartManager;
    private DynamicLineDrawer dynamicLineDrawer;
    private PlayerMovement playerMovement;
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

            GameResultBus.Win();

            Debug.Log("Flowchart Completed!");
            SceneTransition transition = FindAnyObjectByType<SceneTransition>();

            if (transition != null)
            {
                Debug.Log("is not null");
                string sceneName = gameObject.scene.name;
                playerMovement.SetMovementState(true);
                playerMovement.isInPuzzle = false;
                Time.timeScale = 1f;
                transition.UnloadScene(sceneName);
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
using UnityEngine;
using UnityEngine.UI;

public class FlowchartSubmit : MonoBehaviour
{
    private FlowchartManager flowchartManager;
    private DynamicLineDrawer dynamicLineDrawer;
    // FinalPuzzleChecker checker;

    void Start()
    {
        flowchartManager = FindAnyObjectByType<FlowchartManager>();
        dynamicLineDrawer = FindAnyObjectByType<DynamicLineDrawer>();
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
                string sceneName = gameObject.scene.name;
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
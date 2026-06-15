using UnityEngine;

public class FlowchartSubmit : MonoBehaviour
{
    private FlowchartManager flowchartManager;
    private DynamicLineDrawer dynamicLineDrawer;

    void Start()
    {
        flowchartManager = FindAnyObjectByType<FlowchartManager>();
        dynamicLineDrawer = FindAnyObjectByType<DynamicLineDrawer>();
    }

    public void OnSubmitClicked()
    {
        if (flowchartManager == null) return;
        bool isCorrect = flowchartManager.CheckAnswer();

        if (isCorrect)
        {
        Debug.Log("Flowchart Completed!");    
        }
        else
        {
            Debug.Log("Try rearranging your flowchart paths.");
        }
    }

    public void OnResetClicked()
    {
        if (flowchartManager == null) return;
        if (dynamicLineDrawer == null) return;

        flowchartManager.ResetConnection();
        dynamicLineDrawer.ResetVisual();
    }
}
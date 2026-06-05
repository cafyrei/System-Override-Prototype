using UnityEngine;
using UnityEngine.UI;

public class FlowchartSubmit : MonoBehaviour
{
    private FlowchartManager flowchartManager;

    void Start()
    {
        flowchartManager = FindAnyObjectByType<FlowchartManager>();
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
}
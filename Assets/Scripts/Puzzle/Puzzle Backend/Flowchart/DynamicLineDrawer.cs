using UnityEngine;
using System.Collections.Generic;

public class DynamicLineDrawer : MonoBehaviour
{
    public static DynamicLineDrawer Instance;

    [Header("Setup")]
    public Camera uiCamera;
    public GameObject linePrefab; 
    public FlowchartManager flowchartManager;

    private LineRenderer activeLine;
    private FlowchartNode activeStartNode;

    private Dictionary<FlowNodeType, GameObject> spawnedLines = new Dictionary<FlowNodeType, GameObject>();

    void Awake()
    {
        Instance = this;
        if (uiCamera == null) uiCamera = Camera.main;
    }

    public void StartDrawing(FlowchartNode startNode, Vector2 screenPos)
    {
        FlowNodeType startType = startNode.GetCurrentType();
        if (spawnedLines.ContainsKey(startType))
        {
            Destroy(spawnedLines[startType]);
            spawnedLines.Remove(startType);
        }

        activeStartNode = startNode;

        GameObject newLine = Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
        activeLine = newLine.GetComponent<LineRenderer>();
        
        // Temporarily store it in the dictionary
        spawnedLines[startType] = newLine;

        Vector2 startScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, activeStartNode.transform.position);
        activeLine.SetPosition(0, ScreenToWorld(startScreenPos));
        activeLine.SetPosition(1, ScreenToWorld(screenPos));
    }

    public void UpdateDrawing(Vector2 screenPos)
    {
        if (activeLine == null) return;

        Vector2 startScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, activeStartNode.transform.position);
        activeLine.SetPosition(0, ScreenToWorld(startScreenPos));
        activeLine.SetPosition(1, ScreenToWorld(screenPos));
    }

    public void EndDrawing(FlowchartNode endNode)
    {
        if (activeLine == null) return;

        Vector2 endScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, endNode.transform.position);
        activeLine.SetPosition(1, ScreenToWorld(endScreenPos));

        flowchartManager.AddConnection(activeStartNode.GetCurrentType(), endNode.GetCurrentType());

        activeLine = null;
        activeStartNode = null;
    }

    public void CancelDrawing()
    {
        if (activeLine != null)
        {
            FlowNodeType startType = activeStartNode.GetCurrentType();
            if (spawnedLines.ContainsKey(startType))
            {
                spawnedLines.Remove(startType);
            }

            Destroy(activeLine.gameObject);
            activeLine = null;
        }
        activeStartNode = null;
    }

    private Vector3 ScreenToWorld(Vector2 screenPos)
    {
        Vector3 worldPos = uiCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
        return worldPos;
    }
}
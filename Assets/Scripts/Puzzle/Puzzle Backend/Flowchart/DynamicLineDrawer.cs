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

    private Dictionary<FlowchartNode, GameObject> spawnedLines = new Dictionary<FlowchartNode, GameObject>();

    void Awake()
    {
        Instance = this;
        if (uiCamera == null) uiCamera = Camera.main;
    }

    public void StartDrawing(FlowchartNode startNode, Vector2 screenPos)
    {
        if (spawnedLines.ContainsKey(startNode))
        {
            Destroy(spawnedLines[startNode]);
            spawnedLines.Remove(startNode);
        }

        activeStartNode = startNode;

        GameObject newLine = Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
        activeLine = newLine.GetComponent<LineRenderer>();
        
        spawnedLines[startNode] = newLine;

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

        flowchartManager.AddConnection(activeStartNode, endNode);

        activeLine = null;
        activeStartNode = null;
    }

    public void CancelDrawing()
    {
        if (activeLine != null)
        {
            if (spawnedLines.ContainsKey(activeStartNode))
            {
                spawnedLines.Remove(activeStartNode);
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
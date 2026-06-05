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
    private GameObject activeLineObject; 

    // Track lines per node
    private Dictionary<FlowchartNode, List<GameObject>> spawnedLines = new Dictionary<FlowchartNode, List<GameObject>>();

    void Awake()
    {
        Instance = this;
        if (uiCamera == null) uiCamera = Camera.main;
    }

    public void StartDrawing(FlowchartNode startNode, Vector2 screenPos)
    {
        FlowNodeType nodeType = startNode.GetCurrentType();

        if (nodeType == FlowNodeType.End)
            return;


        if (nodeType != FlowNodeType.Decision)
        {
            ClearLinesForNode(startNode);
        }
        else
        {
            if (spawnedLines.ContainsKey(startNode) && spawnedLines[startNode].Count >= 2)
            {
                ClearLinesForNode(startNode);
            }
        }

        activeStartNode = startNode;

        activeLineObject = Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
        activeLine = activeLineObject.GetComponent<LineRenderer>();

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

        // add the tracking entry now that the line is verified
        if (!spawnedLines.ContainsKey(activeStartNode))
        {
            spawnedLines[activeStartNode] = new List<GameObject>();
        }
        spawnedLines[activeStartNode].Add(activeLineObject);

        flowchartManager.AddConnection(activeStartNode, endNode);

        activeLine = null;
        activeLineObject = null;
        activeStartNode = null;
    }

    public void CancelDrawing()
    {
        if (activeLineObject != null)
        {
            Destroy(activeLineObject);
        }
        activeLine = null;
        activeLineObject = null;
        activeStartNode = null;
    }

    public void ClearLinesForNode(FlowchartNode node)
    {
        if (spawnedLines.ContainsKey(node))
        {
            foreach (var line in spawnedLines[node])
            {
                if (line != null) Destroy(line);
            }
            spawnedLines.Remove(node);
        }

        if (flowchartManager != null)
        {
            flowchartManager.RemoveConnection(node);
        }
    }

    public void TrimVisualLinesToOne(FlowchartNode node)
    {
        if (spawnedLines.ContainsKey(node) && spawnedLines[node].Count > 1)
        {
            // Keep the first line, destroy the rest
            GameObject firstLine = spawnedLines[node][0];

            for (int i = 1; i < spawnedLines[node].Count; i++)
            {
                if (spawnedLines[node][i] != null)
                {
                    Destroy(spawnedLines[node][i]);
                }
            }

            spawnedLines[node].Clear();
            spawnedLines[node].Add(firstLine);
        }
    }

    private Vector3 ScreenToWorld(Vector2 screenPos)
    {
        return uiCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
    }
}
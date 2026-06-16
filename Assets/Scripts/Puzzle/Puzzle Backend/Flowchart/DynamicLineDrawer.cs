using UnityEngine;
using System.Collections.Generic;

public class DynamicLineDrawer : MonoBehaviour
{
    public static DynamicLineDrawer Instance;

    [Header("Setup")]
    public GameObject uiLinePrefab;
    public RectTransform scrollContentPanel;
    public FlowchartManager flowchartManager;

    [Tooltip("Main Camera")]
    public Camera canvasCamera;

    private UILineRenderer activeLine;
    private FlowchartNode activeStartNode;
    private GameObject activeLineObject;

    private Dictionary<FlowchartNode, List<GameObject>> spawnedLines = new Dictionary<FlowchartNode, List<GameObject>>();

    private void Awake()
    {
        Instance = this;

        if (canvasCamera == null)
            canvasCamera = Camera.main;
    }

    public void StartDrawing(FlowchartNode startNode, Vector2 screenPos)
    {
        FlowNodeType nodeType = startNode.GetCurrentType();

        if (nodeType == FlowNodeType.End)
            return;

        activeStartNode = startNode;

        activeLineObject = Instantiate(uiLinePrefab, scrollContentPanel);
        activeLine = activeLineObject.GetComponent<UILineRenderer>();

        RectTransform rt = activeLineObject.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = Vector2.zero;

        rt.anchoredPosition = Vector2.zero;
        rt.localPosition = Vector3.zero;
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one;

        UpdateLineDragPosition(screenPos);
    }

    public void UpdateDrawing(Vector2 screenPos)
    {
        if (activeLine == null) return;

        UpdateLineDragPosition(screenPos);
    }

    public void EndDrawing(FlowchartNode endNode)
    {
        if (activeLine == null) return;

        if (endNode == null || endNode == activeStartNode)
        {
            CancelDrawing();
            return;
        }

        FlowNodeType nodeType = activeStartNode.GetCurrentType();

        // Non-decision nodes can only have 1 outgoing line.
        // Clear only after a new valid connection is made.
        if (nodeType != FlowNodeType.Decision)
        {
            ClearLinesForNode(activeStartNode);
        }
        // Decision nodes can only have 2 outgoing lines.
        else if (spawnedLines.ContainsKey(activeStartNode) && spawnedLines[activeStartNode].Count >= 2)
        {
            ClearLinesForNode(activeStartNode);
        }

        SnapLineToNodes(endNode);

        if (!spawnedLines.ContainsKey(activeStartNode))
        {
            spawnedLines[activeStartNode] = new List<GameObject>();
        }

        spawnedLines[activeStartNode].Add(activeLineObject);

        if (flowchartManager != null)
        {
            flowchartManager.AddConnection(activeStartNode, endNode);
        }

        activeLine = null;
        activeLineObject = null;
        activeStartNode = null;
    }

    private void UpdateLineDragPosition(Vector2 mouseScreenPos)
    {
        Vector2 localStartPoint;
        Vector2 localEndPoint;

        Vector2 startScreenPos = RectTransformUtility.WorldToScreenPoint(canvasCamera, activeStartNode.transform.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            scrollContentPanel,
            startScreenPos,
            canvasCamera,
            out localStartPoint
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            scrollContentPanel,
            mouseScreenPos,
            canvasCamera,
            out localEndPoint
        );

        activeLine.SetPositions(localStartPoint, localEndPoint);
    }

    private void SnapLineToNodes(FlowchartNode endNode)
    {
        Vector2 localStartPoint = activeStartNode.transform.localPosition;
        Vector2 localEndPoint = endNode.transform.localPosition;

        activeLine.SetPositions(localStartPoint, localEndPoint);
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
            foreach (GameObject line in spawnedLines[node])
            {
                if (line != null)
                {
                    Destroy(line);
                }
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

    public void ResetVisuals()
    {
        foreach (var pair in spawnedLines)
        {
            foreach (GameObject line in pair.Value)
            {
                if (line != null)
                {
                    Destroy(line);
                }
            }
        }

        spawnedLines.Clear();

        if (activeLineObject != null)
        {
            Destroy(activeLineObject);
        }

        activeLine = null;
        activeLineObject = null;
        activeStartNode = null;
    }
}
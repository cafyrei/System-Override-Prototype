using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Connection
{
    public FlowNodeType from;
    public FlowNodeType to;
}

public class FlowchartManager : MonoBehaviour
{
    public List<Connection> playerConnections = new List<Connection>();
    public List<Connection> correctConnections = new List<Connection>();

    private Dictionary<FlowchartNode, List<Connection>> nodeConnectionMap = new Dictionary<FlowchartNode, List<Connection>>();
    private Dictionary<FlowchartNode, List<FlowchartNode>> nodeTargetMap = new Dictionary<FlowchartNode, List<FlowchartNode>>();

    public void AddConnection(FlowchartNode fromNode, FlowchartNode toNode)
    {
        if (!nodeTargetMap.ContainsKey(fromNode))
        {
            nodeTargetMap[fromNode] = new List<FlowchartNode>();
        }

        if (!nodeTargetMap[fromNode].Contains(toNode))
        {
            nodeTargetMap[fromNode].Add(toNode);
        }

        RefreshConnection(fromNode);
    }

    public void RefreshConnection(FlowchartNode fromNode)
    {
        if (!nodeTargetMap.ContainsKey(fromNode))
            return;

        nodeConnectionMap[fromNode] = new List<Connection>();

        foreach (FlowchartNode toNode in nodeTargetMap[fromNode])
        {
            if (toNode != null)
            {
                nodeConnectionMap[fromNode].Add(new Connection
                {
                    from = fromNode.GetCurrentType(),
                    to = toNode.GetCurrentType()
                });
            }
        }

        RebuildPlayerConnectionsList();
    }

    public void NotifyShapeChanged(FlowchartNode changedNode)
    {
        if (changedNode.GetCurrentType() != FlowNodeType.Decision)
        {
            if (nodeTargetMap.ContainsKey(changedNode) && nodeTargetMap[changedNode].Count > 1)
            {
                FlowchartNode remainingTarget = nodeTargetMap[changedNode][0];

                nodeTargetMap[changedNode].Clear();
                nodeTargetMap[changedNode].Add(remainingTarget);

                if (DynamicLineDrawer.Instance != null)
                {
                    DynamicLineDrawer.Instance.TrimVisualLinesToOne(changedNode);
                }
            }
        }

        if (nodeTargetMap.ContainsKey(changedNode))
        {
            RefreshConnection(changedNode);
        }

        foreach (var pair in nodeTargetMap)
        {
            if (pair.Value.Contains(changedNode))
            {
                RefreshConnection(pair.Key);
            }
        }
    }

    private void RebuildPlayerConnectionsList()
    {
        playerConnections.Clear();

        foreach (var connectionList in nodeConnectionMap.Values)
        {
            playerConnections.AddRange(connectionList);
        }
    }

    public bool CheckAnswer()
    {
        if (playerConnections.Count != correctConnections.Count)
            return false;

        List<Connection> playerPool = new List<Connection>(playerConnections);

        foreach (Connection correct in correctConnections)
        {
            bool foundMatch = false;

            for (int i = 0; i < playerPool.Count; i++)
            {
                if (playerPool[i].from == correct.from && playerPool[i].to == correct.to)
                {
                    playerPool.RemoveAt(i);
                    foundMatch = true;
                    break;
                }
            }

            if (!foundMatch)
                return false;
        }

        return true;
    }

    public void RemoveConnection(FlowchartNode fromNode)
    {
        if (nodeTargetMap.ContainsKey(fromNode))
        {
            nodeTargetMap.Remove(fromNode);
        }

        if (nodeConnectionMap.ContainsKey(fromNode))
        {
            nodeConnectionMap.Remove(fromNode);
        }

        RebuildPlayerConnectionsList();
    }

    public void ResetFlowchart()
    {
        playerConnections.Clear();
        nodeConnectionMap.Clear();
        nodeTargetMap.Clear();

        if (DynamicLineDrawer.Instance != null)
        {
            DynamicLineDrawer.Instance.ResetVisuals();
        }
    }
}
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

    // Store Node temporary as key and data of what it's connected to, then build the playerConnections list from this for easy checking and dynamic updating as players change their flowchart
    private Dictionary<FlowchartNode, List<Connection>> nodeConnectionMap = new Dictionary<FlowchartNode, List<Connection>>();
    private Dictionary<FlowchartNode, List<FlowchartNode>> nodeTargetMap = new Dictionary<FlowchartNode, List<FlowchartNode>>();

    public void AddConnection(FlowchartNode fromNode, FlowchartNode toNode)
    {
        // Intiailize Track first Node
        if (!nodeTargetMap.ContainsKey(fromNode))
        {
            nodeTargetMap[fromNode] = new List<FlowchartNode>();
        }

        // Add next node if not attahc to anything
        if (!nodeTargetMap[fromNode].Contains(toNode))
        {
            nodeTargetMap[fromNode].Add(toNode);
        }

        // Save and Recalculate Connetion
        RefreshConnection(fromNode);
    }

    public void RefreshConnection(FlowchartNode fromNode)
    {
        if (!nodeTargetMap.ContainsKey(fromNode)) return;

        // Refresh
        nodeConnectionMap[fromNode] = new List<Connection>();

        // Build a connection 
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

        if (changedNode.GetCurrentType() != FlowNodeType.Decision) // Not Decision box enymore
        {
            if (nodeTargetMap.ContainsKey(changedNode) && nodeTargetMap[changedNode].Count > 1)
            {
                // Keep First Target, Remove the Rest (And Clean Up Visual Lines)
                FlowchartNode remainingTarget = nodeTargetMap[changedNode][0];
                nodeTargetMap[changedNode].Clear();
                nodeTargetMap[changedNode].Add(remainingTarget);

                DynamicLineDrawer.Instance.TrimVisualLinesToOne(changedNode);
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

        // Create a temporary pool
        List<Connection> playerPool = new List<Connection>(playerConnections);

        // Loop through each connection
        foreach (var correct in correctConnections)
        {
            bool foundMatch = false;

            // Search the remaining pool 
            for (int i = 0; i < playerPool.Count; i++)
            {
                if (playerPool[i].from == correct.from && playerPool[i].to == correct.to)
                {
                    // if FOund then remove from pool check next connection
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

    public void ResetConnection()
    {
        playerConnections.Clear();
        nodeConnectionMap.Clear();
        nodeTargetMap.Clear();
    }
}
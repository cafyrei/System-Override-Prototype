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

    private Dictionary<FlowchartNode, Connection> nodeConnectionMap = new Dictionary<FlowchartNode, Connection>();

    // NEW: Keep track of which nodes connect *to* which nodes so we can read fresh types later
    private Dictionary<FlowchartNode, FlowchartNode> nodeTargetMap = new Dictionary<FlowchartNode, FlowchartNode>();

    public void AddConnection(FlowchartNode fromNode, FlowchartNode toNode)
    {
        // Remember which physical node is connected to which physical node
        nodeTargetMap[fromNode] = toNode;

        // Calculate and save the connection types
        RefreshConnection(fromNode);
    }

    // NEW: Re-reads the current types of the connected nodes and updates the data
    public void RefreshConnection(FlowchartNode fromNode)
    {
        if (!nodeTargetMap.ContainsKey(fromNode)) return;

        FlowchartNode toNode = nodeTargetMap[fromNode];

        nodeConnectionMap[fromNode] = new Connection
        {
            from = fromNode.GetCurrentType(),
            to = toNode.GetCurrentType()
        };

        RebuildPlayerConnectionsList();
    }

    // NEW: Call this if a shape changes to update incoming connections too!
    public void NotifyShapeChanged(FlowchartNode changedNode)
    {
        // 1. Update any line starting FROM this node
        if (nodeTargetMap.ContainsKey(changedNode))
        {
            RefreshConnection(changedNode);
        }

        // 2. Update any line pointing TO this node
        foreach (var pair in nodeTargetMap)
        {
            if (pair.Value == changedNode)
            {
                RefreshConnection(pair.Key);
            }
        }
    }

    private void RebuildPlayerConnectionsList()
    {
        playerConnections.Clear();
        foreach (var conn in nodeConnectionMap.Values)
        {
            playerConnections.Add(conn);
        }
    }

    public bool CheckAnswer()
    {
        if (playerConnections.Count != correctConnections.Count)
            return false;

        foreach (var correct in correctConnections)
        {
            bool found = false;

            foreach (var player in playerConnections)
            {
                if (player.from == correct.from && player.to == correct.to)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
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
}
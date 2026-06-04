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

    public bool HasOutgoingConnection(FlowNodeType fromType)
    {
        foreach (var conn in playerConnections)
        {
            if (conn.from == fromType)
                return true;
        }
        return false;
    }

    public void AddConnection(FlowNodeType from, FlowNodeType to)
    {
        playerConnections.RemoveAll(conn => conn.from == from);

        // Add the fresh connection
        playerConnections.Add(new Connection
        {
            from = from,
            to = to
        });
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
}
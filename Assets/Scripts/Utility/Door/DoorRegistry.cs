using System;
using System.Collections.Generic;

public static class DoorRegistry
{
    private static readonly Dictionary<string, DirectionalDoor> doors = new();

    public static void Register(DirectionalDoor door)
    {
        if (!string.IsNullOrEmpty(door.DoorID))
        {
            doors[door.DoorID] = door;
        }
    }

    public static void Unregister(DirectionalDoor door)
    {
        if (!string.IsNullOrEmpty(door.DoorID))
        {
            doors.Remove(door.DoorID);
        }
    }

    public static void OpenDoor(string doorID)
    {
        if (doors.TryGetValue(doorID, out DirectionalDoor door))
        {
            Console.WriteLine(doorID);
            door.Open();
        }
    }
}
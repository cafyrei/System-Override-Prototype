using UnityEngine;

public enum SpawnType
{
    Core,
    Breakable,
    Unbreakable
}

public class SpawnPoint : MonoBehaviour
{
    public SpawnType spawnType;
}
using UnityEngine;

public class TargetZone : MonoBehaviour
{
    public enum ZoneType
    {
        Bullseye,
        Good,
        Far,
        Missed
    }

    [SerializeField] private ZoneType zone;

    public ZoneType Zone => zone;
}
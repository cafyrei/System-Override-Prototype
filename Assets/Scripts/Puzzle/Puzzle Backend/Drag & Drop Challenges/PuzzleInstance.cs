using System.Collections.Generic;
using UnityEngine;

public class PuzzleInstance : MonoBehaviour
{
    public List<ItemSlot> slots = new List<ItemSlot>();

    private void Awake()
    {
        slots.AddRange(GetComponentsInChildren<ItemSlot>());
    }
}
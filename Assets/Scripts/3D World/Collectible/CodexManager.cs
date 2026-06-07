using UnityEngine;
using System;
using System.Collections.Generic;

public class CodexManager : MonoBehaviour
{
    public static CodexManager Instance;
    private List<CodexEntry> unlockedEntries = new List<CodexEntry>();
    public Action OnCodexUpdated;

    private void Awake()
    {
        Instance = this;
    }

    public void UnlockEntry(CodexEntry entry)
    {
        if (entry == null) return;

        if (unlockedEntries.Contains(entry)) return;

        unlockedEntries.Add(entry);

        OnCodexUpdated?.Invoke();
    }   

    public List<CodexEntry> GetUnlockedEntries()
    {
        return unlockedEntries;
    }
}

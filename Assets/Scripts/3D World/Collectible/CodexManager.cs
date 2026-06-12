using UnityEngine;
using System;
using System.Collections.Generic;

public class CodexManager : MonoBehaviour
{
    public static CodexManager Instance;

    [Header("All Codex Entries")]
    [SerializeField] private List<CodexEntry> allEntries = new List<CodexEntry>();

    private List<CodexEntry> unlockedEntries = new List<CodexEntry>();
    private HashSet<string> unlockedEntryIDs = new HashSet<string>();

    public Action OnCodexUpdated;

    private const string SAVE_KEY = "UnlockedCodexEntries";

    private void Awake()
    {
        Instance = this;
        LoadUnlockedEntries();
    }

    public void UnlockEntry(CodexEntry entry)
    {
        if (entry == null) return;
        if (string.IsNullOrEmpty(entry.entryID)) return;

        if (unlockedEntryIDs.Contains(entry.entryID)) return;

        unlockedEntryIDs.Add(entry.entryID);
        unlockedEntries.Add(entry);

        SaveUnlockedEntries();

        OnCodexUpdated?.Invoke();

        Debug.Log("Unlocked Codex Entry: " + entry.entryName);
    }

    public List<CodexEntry> GetUnlockedEntries()
    {
        return unlockedEntries;
    }

    public bool IsEntryUnlocked(CodexEntry entry)
    {
        if (entry == null) return false;

        return unlockedEntryIDs.Contains(entry.entryID);
    }

    private void SaveUnlockedEntries()
    {
        string savedData = string.Join("|", unlockedEntryIDs);

        PlayerPrefs.SetString(SAVE_KEY, savedData);
        PlayerPrefs.Save();
    }

    private void LoadUnlockedEntries()
    {
        unlockedEntries.Clear();
        unlockedEntryIDs.Clear();

        string savedData = PlayerPrefs.GetString(SAVE_KEY, "");

        if (string.IsNullOrEmpty(savedData)) return;

        string[] savedIDs = savedData.Split('|');

        foreach (string id in savedIDs)
        {
            if (string.IsNullOrEmpty(id)) continue;

            CodexEntry foundEntry = allEntries.Find(entry => entry != null && entry.entryID == id);

            if (foundEntry != null)
            {
                unlockedEntryIDs.Add(id);
                unlockedEntries.Add(foundEntry);
            }
        }

        Debug.Log("Loaded Codex Entries: " + unlockedEntries.Count);
    }

    public void ResetCodex()
    {
        unlockedEntries.Clear();
        unlockedEntryIDs.Clear();

        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();

        OnCodexUpdated?.Invoke();

        Debug.Log("Codex Reset");
    }
}
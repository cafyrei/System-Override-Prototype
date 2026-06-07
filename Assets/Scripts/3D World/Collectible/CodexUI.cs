using System.Collections.Generic;
using UnityEngine;

public class CodexUI : MonoBehaviour
{
    [Header("Fixed UI Slots")]
    [SerializeField] private CodexEntryUISlot[] slotUI;

    [Header("Info Panel")]
    [SerializeField] private CodexInfoPanelUI infoPanel;

    private List<CodexEntry> entries = new List<CodexEntry>();
    private int selectedIndex = 0;

    private void Start()
    {
        if (CodexManager.Instance != null)
        {
            CodexManager.Instance.OnCodexUpdated += RefreshUI;
        }

        RefreshUI();
    }

    private void OnDestroy()
    {
        if (CodexManager.Instance != null)
        {
            CodexManager.Instance.OnCodexUpdated -= RefreshUI;
        }
    }

    public void RefreshUI()
    {
        if (CodexManager.Instance == null) return;

        entries = CodexManager.Instance.GetUnlockedEntries();

        Debug.Log("Refreshing fixed Codex UI. Entries count: " + entries.Count);

        for (int i = 0; i < slotUI.Length; i++)
        {
            int index = i;

            if (i < entries.Count)
            {
                slotUI[i].gameObject.SetActive(true);
                slotUI[i].SetEntry(entries[i], () => SelectEntry(index));
            }
            else
            {
                slotUI[i].gameObject.SetActive(false);
            }
        }

        if (entries.Count > 0)
        {
            selectedIndex = Mathf.Clamp(selectedIndex, 0, entries.Count - 1);
            infoPanel.ShowEntry(entries[selectedIndex]);
        }
        else
        {
            infoPanel.ShowEntry(null);
        }
    }

    private void SelectEntry(int index)
    {
        if (index < 0 || index >= entries.Count) return;

        selectedIndex = index;
        infoPanel.ShowEntry(entries[selectedIndex]);

        Debug.Log("Selected codex entry: " + entries[selectedIndex].entryName);
    }
}
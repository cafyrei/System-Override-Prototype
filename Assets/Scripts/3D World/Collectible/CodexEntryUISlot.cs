using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CodexEntryUISlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI entryNameText;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void SetEntry(CodexEntry entry, Action onClick)
    {
        entryNameText.text = entry.entryName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            Debug.Log("Clicked fixed codex slot: " + entry.entryName);
            onClick?.Invoke();
        });
    }
}
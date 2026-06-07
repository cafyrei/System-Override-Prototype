using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CodexInfoPanelUI : MonoBehaviour
{
    [SerializeField] private Image entryImage;
    [SerializeField] private TextMeshProUGUI entryNameText;

    public void ShowEntry(CodexEntry entry)
    {
        if (entry == null)
        {
            entryImage.sprite = null;
            entryImage.enabled = false;
            entryNameText.text = "";
            return;
        }

        entryImage.enabled = true;
        entryImage.sprite = entry.entrySprite;
        entryNameText.text = entry.entryName;
    }
}
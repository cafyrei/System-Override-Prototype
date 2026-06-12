using UnityEngine;

[CreateAssetMenu(menuName = "Codex/Codex Entry")]
public class CodexEntry : ScriptableObject
{
    [Header("Save ID")]
    public string entryID;

    [Header("Display")]
    public string entryName;
    public Sprite entrySprite;
}
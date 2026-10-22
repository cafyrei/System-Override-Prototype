using UnityEngine;
using Unity.Cinemachine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;
}

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    public Sprite speakerImage;

    [TextArea(2, 5)]
    public string text;

    // public float displayTime = 3f;

    public AudioClip voiceClip;

    public string cutsceneCameraID;
}
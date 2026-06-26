using UnityEngine;

[System.Serializable]
public class BoothLine
{
    [TextArea(2, 5)]
    public string text;

    public AudioClip voiceClip;
}
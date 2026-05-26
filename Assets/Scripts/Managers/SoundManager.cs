using UnityEngine;
using System;

public enum SoundType
    {
        LOCOMOTION, JUMP, LAND, HIT, DEATH,
        SHOOT, AIM,
        OPEN_SKILL, SELECT_SKILL, PULL_ABILITY, KNOCKUP_ABILITY, CARRY_ABILITY, DASH_ABILITY
    }

[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]

public class SoundManager : MonoBehaviour
{

    [Header("Sound List")]
    [SerializeField] private SoundList[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;

    void Awake ()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }


    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        AudioClip[] clips = instance.soundList[(int)sound].Sounds;
        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        instance.audioSource.PlayOneShot(randomClip, volume);
    }

    void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundList, names.Length);
        for (int i = 0; i < soundList.Length; i++)
        {
            soundList[i].name = names[i];
        }
    }
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [SerializeField] public string name;
    [SerializeField] private AudioClip[] sounds;
}

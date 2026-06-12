using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public enum SoundType
{
    LOCOMOTION, JUMP, LAND, HIT, DEATH,
    SHOOT, AIM, CHARGING, CHARGED_SHOOT, 
    OPEN_SKILL, SELECT_SKILL, PULL_ABILITY, KNOCKUP_ABILITY, CARRY_ABILITY, DASH_ABILITY,
    BTN_CLICK, BTN_HOVER,
    COLLECTIBLE_PICKUP, INTERACT_PROMPT, OPEN_QUIZ
}

[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]

public class SoundManager : MonoBehaviour
{

    [Header("Sound List")]
    [SerializeField] private SoundList[] soundList;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI sliderText;
    private static SoundManager instance;
    private AudioSource audioSource;

    void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    void Start ()
    {
        if (!PlayerPrefs.HasKey("gameVolume"))
        {
            PlayerPrefs.SetFloat("gameVolume", 1f);
            Load();
        }
        else
        {
            Load();
        }
    }


    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        if (instance == null)
        {
            Debug.LogError("SoundManager instance is NULL");
            return;
        }

        int index = (int)sound;

        if (index < 0 || index >= instance.soundList.Length)
        {
            Debug.LogError($"Sound index out of range: {sound}");
            return;
        }

        AudioClip[] clips = instance.soundList[index].Sounds;

        if (clips == null || clips.Length == 0)
        {
            Debug.LogWarning($"No audio clips assigned for sound: {sound}");
            return;
        }

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];

        if (randomClip == null)
        {
            Debug.LogWarning($"Null clip found in sound: {sound}");
            return;
        }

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


    // OPTION SETTINGS
    public void ChangeVolume()
    {
        audioSource.volume = slider.value;
        sliderText.text = Mathf.Ceil(slider.value * 100).ToString();
    }

    private void Load()
    {
        slider.value = PlayerPrefs.GetFloat("gameVolume");
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("gameVolume",  slider.value);
    }
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [SerializeField] public string name;
    [SerializeField] private AudioClip[] sounds;
}

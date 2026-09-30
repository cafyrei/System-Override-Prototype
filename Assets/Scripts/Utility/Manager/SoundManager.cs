using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public enum SoundType
{
    R_FOOT, L_FOOT, JUMP, LAND, HIT, DEATH,
    SHOOT, AIM, CHARGED_SHOOT,
    OPEN_SKILL, SELECT_SKILL, PULL_ABILITY, KNOCKUP_ABILITY, CARRY_ABILITY, DASH_ABILITY,
    BTN_CLICK, BTN_HOVER,
    COLLECTIBLE_PICKUP, INTERACT_PROMPT, OPEN_QUIZ,
    IGOR_LEFT_FOOT, IGOR_RIGHT_FOOT,

    R_FOOT_WALK, L_FOOT_WALK,

    CORRECT_ANSWER, INCORRECT_ANSWER, OBJECTIVE_CHANGE,

    CANNON_SFX,
    TEXT_SHOW_SFX,
    FADE_SFX,
    AYLIT_SHOOT,
    ARCHON_DOWN, ARCHON_ATTACK
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [Header("Sound Database")]
    [SerializeField] private SoundList[] soundList;

    [Header("3D Audio Prefab")]
    [SerializeField] private AudioSource soundFXPrefab;

    [Header("Pool Settings")]
    [SerializeField] private int poolSize = 40;

    [Header("Safety (IMPORTANT for 50+ bots)")]
    [SerializeField] private int maxSimultaneousSounds = 25;

    [Header("UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI sliderText;

    [Header("Audio Mixer")]
    [SerializeField] AudioMixer audioMixer;

    private static SoundManager instance;
    [SerializeField] private AudioSource audioSource2D;

    private AudioSource[] pool;
    private int poolIndex;
    private float masterVolume = 1f;
    private int active3DSoundCount;

    public bool sfxMute;
    public bool musicMute;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        // audioSource2D = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    private void OnValidate()
    {
        SyncEnumNames();
    }

    void Start()
    {
        masterVolume = PlayerPrefs.GetFloat("gameVolume", 1f);

        // slider = GameObject.Find("VolSlider").GetComponent<Slider>();

        // sliderText = GameObject.Find("VolText").GetComponent<TextMeshProUGUI>();

        if (slider != null)
        {
            slider.value = masterVolume;
            slider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }

        ApplyVolume();
        UpdateVolumeText();

        // Instantiate structural array
        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = CreatePoolObject();
        }
    }

    void Update()
    {
        // Zero-allocation loop counting actively playing audio sources
        int currentActiveCount = 0;

        for (int i = 0; i < poolSize; i++)
        {
            if (pool[i].gameObject.activeInHierarchy)
            {
                if (!pool[i].isPlaying)
                {
                    pool[i].gameObject.SetActive(false);
                }
                else
                {
                    currentActiveCount++;
                }
            }
        }

        active3DSoundCount = currentActiveCount;
    }

    // =========================
    // 2D SOUND
    // =========================
    public static void PlaySound(SoundType sound, float volumeScale = 1f)
    {
        if (instance == null || instance.sfxMute) return;

        AudioClip clip = instance.GetRandomClip(sound);
        if (clip == null) return;

        instance.audioSource2D.PlayOneShot(clip, volumeScale * instance.masterVolume);
    }

    // =========================
    // 3D SOUND
    // =========================
    public static void Play3DSound(SoundType sound, Vector3 position, float volumeScale = 1f)
    {
        if (instance == null || instance.sfxMute) return;

        // Efficient capping mechanism 
        if (instance.active3DSoundCount >= instance.maxSimultaneousSounds)
            return;

        AudioClip clip = instance.GetRandomClip(sound);
        if (clip == null) return;

        AudioSource src = instance.GetPooledSource();

        src.transform.position = position;
        src.gameObject.SetActive(true);

        src.clip = clip;
        src.volume = volumeScale * instance.masterVolume;
        src.Play();
    }

    private AudioSource GetPooledSource()
    {
        for (int i = 0; i < poolSize; i++)
        {
            int index = (poolIndex + i) % poolSize;

            if (!pool[index].isPlaying)
            {
                poolIndex = (index + 1) % poolSize;
                return pool[index];
            }
        }

        Debug.LogWarning("SoundManager: Pool exhausted! Stealing an active AudioSource.");
        AudioSource stolenSrc = pool[poolIndex];
        stolenSrc.Stop(); 

        poolIndex = (poolIndex + 1) % poolSize;
        return stolenSrc;
    }

    private AudioSource CreatePoolObject()
    {
        AudioSource src = Instantiate(soundFXPrefab, transform);
        src.gameObject.SetActive(false);
        return src;
    }

    // =========================
    // AUDIO CLIP RETRIEVAL
    // =========================
    private AudioClip GetRandomClip(SoundType sound)
    {
        int index = (int)sound;

        if (index < 0 || index >= soundList.Length)
            return null;

        AudioClip[] clips = soundList[index].Sounds;

        if (clips == null || clips.Length == 0)
            return null;

        return clips[UnityEngine.Random.Range(0, clips.Length)];
    }

    // =========================
    // VOLUME MANAGEMENT
    // =========================

    private void ApplyVolume()
    {
        float volume = Mathf.Log10(Mathf.Clamp(masterVolume, 0.0001f, 1f)) * 20f;

        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", volume);
        }

        if (audioSource2D != null)
        {
            audioSource2D.volume = masterVolume;
        }
    }
    public void ChangeVolume()
    {
        if (slider == null) return;

        OnVolumeSliderChanged(slider.value);
    }

    private void OnVolumeSliderChanged(float value)
    {
        masterVolume = value;
        ApplyVolume();
        UpdateVolumeText();
        Save();
    }

    private void UpdateVolumeText()
    {
        if (sliderText != null)
            sliderText.text = Mathf.Ceil(masterVolume * 100).ToString();
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("gameVolume", masterVolume);
        PlayerPrefs.Save();
    } 

    // =========================
    // BUTTON MANAGEMENT
    // =========================


    public void ToggleSFXMute(bool state)
    {
        sfxMute = state;
        SetVolume("SFX", sfxMute);
    }

    public void ToggleMusicMute(bool state)
    {
        musicMute = state;
        SetVolume("Music", musicMute);
    }

    public void SetVolume(string property, bool state)
    {
        audioMixer.SetFloat(property, state ? -80f : 0f);
    }

    // =========================
    // EDITOR ENUM TOOLS
    // =========================
    [ContextMenu("Sync Enum Names")]
    private void SyncEnumNames()
    {
        string[] names = Enum.GetNames(typeof(SoundType));

        Array.Resize(ref soundList, names.Length);

        for (int i = 0; i < soundList.Length; i++)
            soundList[i].name = names[i];
    }
}

[Serializable]
public struct SoundList
{
    public string name;
    [SerializeField] private AudioClip[] sounds;
    public AudioClip[] Sounds => sounds;
}
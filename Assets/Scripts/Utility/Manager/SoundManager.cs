using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public enum SoundType
{
    R_FOOT, L_FOOT, JUMP, LAND, HIT, DEATH,
    SHOOT, AIM, CHARGED_SHOOT,
    OPEN_SKILL, SELECT_SKILL, PULL_ABILITY, KNOCKUP_ABILITY,
    CARRY_ABILITY, DASH_ABILITY,
    BTN_CLICK, BTN_HOVER,
    COLLECTIBLE_PICKUP, INTERACT_PROMPT, OPEN_QUIZ,
    IGOR_LEFT_FOOT, IGOR_RIGHT_FOOT,
    R_FOOT_WALK, L_FOOT_WALK,
    CORRECT_ANSWER, INCORRECT_ANSWER, OBJECTIVE_CHANGE,
    CANNON_SFX, TEXT_SHOW_SFX, FADE_SFX, AYLIT_SHOOT,
    ARCHON_DOWN, ARCHON_ATTACK
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Sound Database")]
    [SerializeField] private SoundList[] soundList;

    [Header("3D Audio Prefab")]
    [SerializeField] private AudioSource soundFXPrefab;

    [Header("Pool Settings")]
    [SerializeField] private int poolSize = 40;
    [SerializeField] private int maxSimultaneousSounds = 25;

    [Header("Scene UI Object Names")]
    [SerializeField] private string sliderObjectName = "VolSlider";
    [SerializeField] private string sliderTextObjectName = "VolText";
    // [SerializeField] private string sfxToggleObjectName = "SFXToggle";
    // [SerializeField] private string musicToggleObjectName = "MusicToggle";

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource2D;

    private Slider slider;
    private TextMeshProUGUI sliderText;
    private Toggle sfxToggle;
    private Toggle musicToggle;

    private AudioSource[] pool;
    private int poolIndex;
    private float masterVolume = 1f;
    private int active3DSoundCount;

    public bool sfxMute;
    public bool musicMute;

    private const string VolumeKey = "gameVolume";
    private const string SFXMuteKey = "sfxMute";
    private const string MusicMuteKey = "musicMute";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // This object must be a root-level GameObject.
        DontDestroyOnLoad(gameObject);

        // Load saved settings before connecting the UI.
        masterVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        sfxMute = PlayerPrefs.GetInt(SFXMuteKey, 0) == 1;
        musicMute = PlayerPrefs.GetInt(MusicMuteKey, 0) == 1;

        // Use the AudioSource on this manager for 2D sounds if not assigned.
        if (audioSource2D == null)
            audioSource2D = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindSceneUI();
    }

    private void Start()
    {
        ApplyVolume();
        ApplyMuteSettings();

        // Create the pooled audio sources once.
        pool = new AudioSource[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = CreatePoolObject();
        }

        // Also bind the current scene's UI.
        BindSceneUI();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindSceneUI();
        ApplyVolume();
        ApplyMuteSettings();
    }

    // =========================
    // SCENE UI BINDING
    // =========================

    private void BindSceneUI()
    {
        // Remove listeners from the previous scene's UI.
        UnbindSceneUI();

        // Search loaded scenes INCLUDING inactive objects, such as UI inside a closed Options panel.
        slider = FindComponentByTag<Slider>(sliderObjectName);
        sliderText = FindComponentByTag<TextMeshProUGUI>(sliderTextObjectName);
        // sfxToggle = FindComponentByTag<Toggle>(sfxToggleObjectName);
        // musicToggle = FindComponentByTag<Toggle>(musicToggleObjectName);

        if (slider != null)
        {
            slider.SetValueWithoutNotify(masterVolume);
            slider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }

        if (sfxToggle != null)
        {
            sfxToggle.SetIsOnWithoutNotify(sfxMute);
            sfxToggle.onValueChanged.AddListener(ToggleSFXMute);
        }

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(musicMute);
            musicToggle.onValueChanged.AddListener(ToggleMusicMute);
        }

        UpdateVolumeText();

        Debug.Log(
            $"SoundManager: UI bound in scene '{SceneManager.GetActiveScene().name}'. " +
            $"Slider: {slider != null}, Text: {sliderText != null}, " +
            $"SFX Toggle: {sfxToggle != null}, Music Toggle: {musicToggle != null}"
        );
    }

    private T FindComponentByTag<T>(string targetTag) where T : Component
    {
        if (string.IsNullOrWhiteSpace(targetTag))
            return null;

        T[] components = FindObjectsByType<T>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (T component in components)
        {
            if (component != null && component.gameObject.CompareTag(targetTag))
                return component;
        }

        return null;
    }

    private void UnbindSceneUI()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnVolumeSliderChanged);

        // if (sfxToggle != null)
        //     sfxToggle.onValueChanged.RemoveListener(ToggleSFXMute);

        // if (musicToggle != null)
        //     musicToggle.onValueChanged.RemoveListener(ToggleMusicMute);

        slider = null;
        sliderText = null;
        // sfxToggle = null;
        // musicToggle = null;
    }

    // =========================
    // 2D SOUND
    // =========================

    public static void PlaySound(SoundType sound, float volumeScale = 1f)
    {
        if (Instance == null || Instance.sfxMute)
            return;

        AudioClip clip = Instance.GetRandomClip(sound);

        if (clip == null || Instance.audioSource2D == null)
            return;

        Instance.audioSource2D.PlayOneShot(
            clip,
            volumeScale * Instance.masterVolume
        );
    }

    // =========================
    // 3D SOUND
    // =========================

    public static void Play3DSound(
        SoundType sound,
        Vector3 position,
        float volumeScale = 1f)
    {
        if (Instance == null || Instance.sfxMute)
            return;

        if (Instance.pool == null ||
            Instance.active3DSoundCount >= Instance.maxSimultaneousSounds)
            return;

        AudioClip clip = Instance.GetRandomClip(sound);

        if (clip == null)
            return;

        AudioSource source = Instance.GetPooledSource();

        source.transform.position = position;
        source.gameObject.SetActive(true);
        source.clip = clip;
        source.volume = volumeScale * Instance.masterVolume;
        source.Play();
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

        Debug.LogWarning(
            "SoundManager: Pool exhausted! Stealing an active AudioSource."
        );

        AudioSource stolenSource = pool[poolIndex];
        stolenSource.Stop();

        poolIndex = (poolIndex + 1) % poolSize;
        return stolenSource;
    }

    private AudioSource CreatePoolObject()
    {
        if (soundFXPrefab == null)
        {
            Debug.LogError("SoundManager: Sound FX Prefab is not assigned!");
            return null;
        }

        AudioSource source = Instantiate(soundFXPrefab, transform);
        source.gameObject.SetActive(false);
        return source;
    }

    // =========================
    // AUDIO CLIP RETRIEVAL
    // =========================

    private AudioClip GetRandomClip(SoundType sound)
    {
        int index = (int)sound;

        if (soundList == null ||
            index < 0 ||
            index >= soundList.Length)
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
        float volume = Mathf.Log10(
            Mathf.Clamp(masterVolume, 0.0001f, 1f)
        ) * 20f;

        if (audioMixer != null)
            audioMixer.SetFloat("MasterVolume", volume);

        if (audioSource2D != null)
            audioSource2D.volume = masterVolume;
    }

    private void OnVolumeSliderChanged(float value)
    {
        masterVolume = Mathf.Clamp01(value);

        ApplyVolume();
        UpdateVolumeText();
        Save();
    }

    public void ChangeVolume()
    {
        if (slider != null)
            OnVolumeSliderChanged(slider.value);
    }

    private void UpdateVolumeText()
    {
        if (sliderText != null)
            sliderText.text =
                Mathf.CeilToInt(masterVolume * 100f).ToString();
    }

    // =========================
    // MUTE MANAGEMENT
    // =========================

    public void ToggleSFXMute(bool state)
    {
        sfxMute = state;
        ApplyMuteSettings();
        SaveMuteSettings();
    }

    public void ToggleMusicMute(bool state)
    {
        musicMute = state;
        ApplyMuteSettings();
        SaveMuteSettings();
    }

    private void ApplyMuteSettings()
    {
        SetVolume("SFX", sfxMute);
        SetVolume("Music", musicMute);
    }

    private void SetVolume(string property, bool muted)
    {
        if (audioMixer == null)
            return;

        bool success = audioMixer.SetFloat(
            property,
            muted ? -80f : 0f
        );

        if (!success)
        {
            Debug.LogWarning(
                $"SoundManager: Could not set Audio Mixer parameter '{property}'. " +
                "Check that the parameter is exposed and named correctly."
            );
        }
    }

    // =========================
    // SAVE SETTINGS
    // =========================

    public void Save()
    {
        PlayerPrefs.SetFloat(VolumeKey, masterVolume);
        SaveMuteSettings();
    }

    private void SaveMuteSettings()
    {
        PlayerPrefs.SetInt(SFXMuteKey, sfxMute ? 1 : 0);
        PlayerPrefs.SetInt(MusicMuteKey, musicMute ? 1 : 0);
        PlayerPrefs.Save();
    }

    // =========================
    // EDITOR ENUM TOOLS
    // =========================

    private void OnValidate()
    {
        SyncEnumNames();
    }

    [ContextMenu("Sync Enum Names")]
    private void SyncEnumNames()
    {
        string[] names = Enum.GetNames(typeof(SoundType));

        if (soundList == null)
            soundList = new SoundList[names.Length];

        Array.Resize(ref soundList, names.Length);

        for (int i = 0; i < soundList.Length; i++)
        {
            SoundList item = soundList[i];
            item.name = names[i];
            soundList[i] = item;
        }
    }
}

[Serializable]
public struct SoundList
{
    public string name;

    [SerializeField] private AudioClip[] sounds;

    public AudioClip[] Sounds => sounds;
}
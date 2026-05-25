using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] private AudioSource soundFXObject;
    void Awake()
    {
        instance = this;
    }

    // Play Sound Once
    public void PlaySoundFXClip(AudioClip audioClip, Transform transform, float volume)
        {
            AudioSource audioSource = Instantiate(soundFXObject, transform.position, Quaternion.identity);

            audioSource.clip = audioClip;
            audioSource.volume = volume;
            audioSource.Play();
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }

    // Play Sound Once (Overload function)
    public void PlaySoundFXClip(AudioClip audioClip, float volume)
        {
            AudioSource audioSource = Instantiate(soundFXObject, transform.position, Quaternion.identity);

            audioSource.clip = audioClip;
            audioSource.volume = volume;
            audioSource.Play();
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }

    // Play Sound with Random Variation
    public void PlayRandomSoundFXClip(AudioClip[] audioClip, Transform transform, float volume)
    {

        int rand =  Random.Range(0, audioClip.Length);
        AudioSource audioSource = Instantiate(soundFXObject, transform.position, Quaternion.identity);

        audioSource.clip = audioClip[rand];
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

    public void StartLoopingSound(AudioClip clip, float volume)
    {
    if (soundFXObject.isPlaying &&
        soundFXObject.clip == clip)
        return;

    soundFXObject.clip = clip;
    soundFXObject.volume = volume;
    soundFXObject.loop = true;
    soundFXObject.Play();
    }

    public void StartRandomLoopingSound(AudioClip[] clip, float volume)
    {

        int rand =  Random.Range(0, clip.Length);
        if (soundFXObject.isPlaying &&
            soundFXObject.clip == clip[rand])
            return;

        soundFXObject.clip = clip[rand];
        soundFXObject.volume = volume;
        soundFXObject.loop = true;
        soundFXObject.Play();
    }
}

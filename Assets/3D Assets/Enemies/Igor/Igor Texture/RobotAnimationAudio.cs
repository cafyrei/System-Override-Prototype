using UnityEngine;

public class RobotAnimationAudio : MonoBehaviour
{
    public void TriggerFootstep(int soundTypeIndex)
    {
        SoundType selectedSound = (SoundType)soundTypeIndex;

        // SoundManager.Play3DSound(selectedSound, transform.position, 1f);
    }
}
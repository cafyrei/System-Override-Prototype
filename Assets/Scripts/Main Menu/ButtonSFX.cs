using UnityEngine;

public class ButtonSFX : MonoBehaviour
{
    public void PlayHoverSound() => SoundManager.PlaySound(SoundType.BTN_HOVER);

    public void PlayClickSound() => SoundManager.PlaySound(SoundType.BTN_CLICK);
}

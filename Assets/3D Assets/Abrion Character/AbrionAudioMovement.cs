using UnityEngine;

public class AbrionAudioMovement : MonoBehaviour
{
    private CharacterController controller;

    private void Awake()
    {
        // Automatically finds the CharacterController on the parent player object
        controller = GetComponentInParent<CharacterController>();
    }

    public void TriggerFootstep(int soundTypeIndex)
    {
        if (controller != null)
        {
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
            if (horizontalVelocity.magnitude < 0.5f)
            {
                return;
            }
        }

        SoundType selectedSound = (SoundType)soundTypeIndex;

        SoundManager.Play3DSound(selectedSound, transform.position, 0.3f);
    }
}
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
            // The CharacterController.velocity.magnitude gives us the ACTUAL real-time speed.
            // If the player is idling or smoothly blending to a stop and drops below 0.5 units/sec,
            // kill the audio instantly.
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
            if (horizontalVelocity.magnitude < 0.5f)
            {
                return;
            }
        }

        // Convert the incoming integer to your SoundType enum
        SoundType selectedSound = (SoundType)soundTypeIndex;

        // Uses your 3D spatial pool so footsteps are positioned dynamically at the character's feet!
        SoundManager.Play3DSound(selectedSound, transform.position, 0.3f);
    }
}
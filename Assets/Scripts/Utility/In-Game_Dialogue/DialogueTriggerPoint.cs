using UnityEngine;

public class DialogueTriggerPoint : MonoBehaviour
{
    [SerializeField] private DialogueData dialogueData;
    [SerializeField] private bool playOnce = true;

    private bool hasPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed && playOnce) return;

        if (other.CompareTag("Player"))
        {
            hasPlayed = true;
            DialogueManager.Instance.StartDialogue(dialogueData);
            gameObject.SetActive(false);
        }
    }
}
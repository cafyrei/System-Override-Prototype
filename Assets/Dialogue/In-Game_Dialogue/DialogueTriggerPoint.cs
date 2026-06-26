using System.Collections;
using UnityEngine;

public class DialogueTriggerPoint : MonoBehaviour
{
    [SerializeField] private DialogueData dialogueData;

    [Header("Settings")]
    [SerializeField] private bool playOnce = true;
    [SerializeField] private float dialogueDelay = 1f;

    private bool hasPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
    {
        if (hasPlayed && playOnce) return;

        hasPlayed = true;
        StartCoroutine(StartDialogueAfterDelay());
    }

    private IEnumerator StartDialogueAfterDelay()
    {
        yield return new WaitForSeconds(dialogueDelay);

        DialogueManager.Instance.StartDialogue(dialogueData);

        if (playOnce)
            gameObject.SetActive(false);
    }
}
using System.Collections;
using UnityEngine;

public class RepeatingDialogue : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueData dialogueData;

    [Header("Settings")]
    [SerializeField] private float repeatDelay = 10f;

    private Coroutine repeatCoroutine;

    private void OnEnable()
    {
        DataDrone.OnCorrectAnswer += StopRepeating;
    }

    private void OnDisable()
    {
        DataDrone.OnCorrectAnswer -= StopRepeating;
    }

    public void StartRepeating()
    {
        if (repeatCoroutine != null)
            return;

        repeatCoroutine = StartCoroutine(RepeatDialogue());
    }

    public void StopRepeating()
    {
        if (repeatCoroutine != null)
        {
            StopCoroutine(repeatCoroutine);
            repeatCoroutine = null;
        }
    }

    private IEnumerator RepeatDialogue()
    {
        // Ask the question immediately
        DialogueManager.Instance.StartDialogue(dialogueData);

        while (true)
        {
            yield return new WaitForSeconds(repeatDelay);

            // Don't interrupt if another dialogue is currently playing
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(dialogueData);
            }
        }
    }
}
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Audio")]
    [SerializeField] private AudioSource voiceSource;

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image speakerImage;

    private Coroutine dialogueRoutine;

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueData dialogueData)
    {
        if (dialogueRoutine != null)
            StopCoroutine(dialogueRoutine);

        dialogueRoutine = StartCoroutine(AutoDialogue(dialogueData));
    }

    private IEnumerator AutoDialogue(DialogueData dialogueData)
    {
        dialoguePanel.SetActive(true);

        foreach (DialogueLine line in dialogueData.lines)
        {
            speakerNameText.text = line.speakerName;
            dialogueText.text = line.text;
            speakerImage.sprite = line.speakerImage;

            float waitTime = line.displayTime;

            if (line.voiceClip != null)
            {
                voiceSource.Stop();
                voiceSource.clip = line.voiceClip;
                voiceSource.Play();

                waitTime = Mathf.Max(waitTime, line.voiceClip.length);
            }

            yield return new WaitForSeconds(waitTime);
        }

        voiceSource.Stop();
        dialoguePanel.SetActive(false);
        dialogueRoutine = null;
    }
}
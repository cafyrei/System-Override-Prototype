using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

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

            yield return new WaitForSeconds(line.displayTime);
        }

        dialoguePanel.SetActive(false);
        dialogueRoutine = null;
    }
}
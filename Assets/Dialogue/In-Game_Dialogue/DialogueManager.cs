using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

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
    [SerializeField] private ModuleWheelSelector moduleWheelUI;

    [Header("Typing Settings")]
    [SerializeField] private float typingSpeed = 0.03f;
    [SerializeField] private float readingDelay = 1.25f;

    private Coroutine dialogueRoutine;
    private bool isTyping = false;
    public bool IsDialogueRunning { get; private set; }

    private void Awake()
    {
        Instance = this;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void StartDialogue(DialogueData dialogueData)
    {
        if (dialoguePanel == null)
        {
            Debug.LogWarning("DialoguePanel missing. Dialogue aborted.");
            return;
        }

        if (dialogueRoutine != null)
            StopCoroutine(dialogueRoutine);

        dialogueRoutine = StartCoroutine(AutoDialogue(dialogueData));
    }

private IEnumerator AutoDialogue(DialogueData dialogueData)
{
    dialoguePanel.SetActive(true);
    IsDialogueRunning = true;

    foreach (DialogueLine line in dialogueData.lines)
    {
        // Camera switching
        if (!string.IsNullOrEmpty(line.cutsceneCameraID) &&
            CutsceneCameraRegistry.Instance != null)
        {
            CutsceneCameraRegistry.Instance.Activate(line.cutsceneCameraID);
        }

        // UI setup
        speakerNameText.text = line.speakerName;
        speakerImage.sprite = line.speakerImage;

        // Play and loop voice audio
        if (line.voiceClip != null)
        {
            voiceSource.Stop();
            voiceSource.clip = line.voiceClip;
            voiceSource.loop = true;
            voiceSource.Play();
        }

        // Type text and wait until finished
        yield return StartCoroutine(TypeLine(line.text));

        // Stop audio when typing finishes
        voiceSource.Stop();
        voiceSource.loop = false;

        yield return new WaitForSeconds(readingDelay);
    }

    // Cleanup
    voiceSource.Stop();
    voiceSource.loop = false;

    if (CutsceneCameraRegistry.Instance != null)
    {
        CutsceneCameraRegistry.Instance.ResetToDefault();
    }

    dialoguePanel.SetActive(false);
    IsDialogueRunning = false;
    dialogueRoutine = null;
}

    private IEnumerator TypeLine(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}
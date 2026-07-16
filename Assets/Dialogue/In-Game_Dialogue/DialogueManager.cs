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

    [Header("Typing Settings")]
    [SerializeField] private float typingSpeed = 0.03f;

    private Coroutine dialogueRoutine;
    private bool isTyping = false;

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

        foreach (DialogueLine line in dialogueData.lines)
        {
            // Camera switching
            if (!string.IsNullOrEmpty(line.cutsceneCameraID) && CutsceneCameraRegistry.Instance != null)
            {
                CutsceneCameraRegistry.Instance.Activate(line.cutsceneCameraID);
            }

            // UI setup
            speakerNameText.text = line.speakerName;
            speakerImage.sprite = line.speakerImage;

            // Play voice
            float waitTime = line.displayTime;

            if (line.voiceClip != null)
            {
                voiceSource.Stop();
                voiceSource.clip = line.voiceClip;
                voiceSource.Play();

                waitTime = Mathf.Max(waitTime, line.voiceClip.length);
            }

            StartCoroutine(TypeLine(line.text)); 

            if (line.voiceClip != null)
            {
                yield return new WaitWhile(() => voiceSource.isPlaying);
            }
            else
            {
                yield return new WaitForSeconds(line.displayTime);
            }
        }

        // Cleanup
        voiceSource.Stop();

        if (CutsceneCameraRegistry.Instance != null)
        {
            CutsceneCameraRegistry.Instance.ResetToDefault();
        }

        dialoguePanel.SetActive(false);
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
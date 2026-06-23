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

    private Coroutine dialogueRoutine;

    // Tracks the currently active cutscene camera
    private CinemachineCamera currentCutsceneCamera;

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
            if (!string.IsNullOrEmpty(line.cutsceneCameraID) && CutsceneCameraRegistry.Instance != null)
            {
                CutsceneCameraRegistry.Instance.Activate(line.cutsceneCameraID);
            }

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

        if (CutsceneCameraRegistry.Instance != null)
        {
            CutsceneCameraRegistry.Instance.ResetToDefault();
        }

        dialoguePanel.SetActive(false);
        dialogueRoutine = null;
    }
}
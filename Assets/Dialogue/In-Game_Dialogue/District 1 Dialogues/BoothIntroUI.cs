using System;
using TMPro;
using UnityEngine;

public class BoothIntroUI : MonoBehaviour
{
    public static BoothIntroUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private AudioSource audioSource;

    private BoothLine[] lines;
    private int currentLine;

    private Action onFinished;

    private PlayerInputHandler inputHandler;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    private void Start()
    {
        inputHandler = FindAnyObjectByType<PlayerInputHandler>();
    }

    public void StartIntro(BoothLine[] introLines, Action callback)
    {
        lines = introLines;
        currentLine = 0;
        onFinished = callback;

        panel.SetActive(true);

        ShowLine();
    }

    private void Update()
    {
        if (!panel.activeSelf) return;

        if (inputHandler != null && inputHandler.AttackTap)
        {
            NextLine();
        }
    }

    void ShowLine()
    {
        dialogueText.text = lines[currentLine].text;

        if (lines[currentLine].voiceClip != null)
        {
            audioSource.Stop();
            audioSource.clip = lines[currentLine].voiceClip;
            audioSource.Play();
        }
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine >= lines.Length)
        {
            panel.SetActive(false);

            audioSource.Stop();

            onFinished?.Invoke();

            return;
        }

        ShowLine();
    }
}
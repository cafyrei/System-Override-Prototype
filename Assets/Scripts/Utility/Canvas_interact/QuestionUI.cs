using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionUI : MonoBehaviour
{
    QuestionPuzzle puzzle;

    [Header("Dialogue")]
    [TextArea(2, 5)]
    private Image parentImage;
    [SerializeField] private string[] dialogueLines;
    private AudioClip[] dialogueClips;

    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject questionPanel;
    [SerializeField] private AudioSource audioSource;

    PlayerInputHandler inputHandler;
    private int currentLine;

    private bool hasTappedThisFrame = false;

    void Awake()
    {
        inputHandler = FindAnyObjectByType<PlayerInputHandler>();
        parentImage = GetComponent<Image>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = FindAnyObjectByType<AudioSource>();
        }
    }

    void Start()
    {
        Color c = parentImage.color;
        c.a = 0f;
        parentImage.color = c;

        if (inputHandler == null)
            Debug.Log("Input Handler for panel is null");
    }

    public void Init(QuestionPuzzle qp, AudioClip[] customClips = null)
    {
        CanvasManager.Instance.SetCanvasState(false);
        puzzle = qp;
        currentLine = 0;
        dialogueClips = customClips;

        questionPanel.SetActive(false);
        dialoguePanel.SetActive(true);

        if (dialogueLines.Length > 0)
        {
            dialogueText.text = dialogueLines[0];
            PlayCurrentAudio();
        }
        else
        {
            ShowQuestion();
        }
    }

    private void Update()
    {
        if (dialoguePanel.activeSelf && inputHandler.AttackTap)
        {
            if (!hasTappedThisFrame)
            {
                hasTappedThisFrame = true;
                NextLine();
            }
        }
        else
        {
            hasTappedThisFrame = false;
        }
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            if (audioSource != null) audioSource.Stop();

            ShowQuestion();
            return;
        }

        dialogueText.text = dialogueLines[currentLine];
        PlayCurrentAudio();
    }

    void PlayCurrentAudio()
    {
        if (audioSource == null) return;
        audioSource.Stop();

        if (dialogueClips == null || dialogueClips.Length == 0) return;

        if (currentLine < dialogueClips.Length && dialogueClips[currentLine] != null)
        {
            audioSource.clip = dialogueClips[currentLine];

            // Debug.Log(audioSource.gameObject.name);
            // Debug.Log(audioSource.enabled);
            // Debug.Log(audioSource.gameObject.activeInHierarchy);

            audioSource.Play();
        }
    }

    void ShowQuestion()
    {
        Color c = parentImage.color;
        c.a = .6f;
        parentImage.color = c;

        dialoguePanel.SetActive(false);
        questionPanel.SetActive(true);
    }

    public void Answer(bool value)
    {
        if (puzzle == null)
        {
            Debug.LogError("Puzzle reference is null!");
            return;
        }

        puzzle.Answer(value);
        CanvasManager.Instance.SetCanvasState(true);
    }
}

// using TMPro;
// using UnityEngine;
// using UnityEngine.UI;

// public class QuestionUI : MonoBehaviour
// {
//     QuestionPuzzle puzzle;

//     [Header("Dialogue")]
//     private Image parentImage;

//     [TextArea(2, 5)]
//     [SerializeField] private string[] dialogueLines;

//     private AudioClip[] dialogueClips;

//     [SerializeField] private TMP_Text dialogueText;
//     [SerializeField] private GameObject dialoguePanel;
//     [SerializeField] private GameObject questionPanel;
//     [SerializeField] private AudioSource audioSource;

//     PlayerInputHandler inputHandler;
//     private int currentLine;

//     private bool hasTappedThisFrame = false;
//     private bool canUseDialogue = false;

//     void Awake()
//     {
//         inputHandler = FindAnyObjectByType<PlayerInputHandler>();
//         parentImage = GetComponent<Image>();

//         if (audioSource == null)
//         {
//             audioSource = GetComponent<AudioSource>();
//         }

//         if (audioSource == null)
//         {
//             audioSource = FindAnyObjectByType<AudioSource>();
//         }
//     }

//     void Start()
//     {
//         if (parentImage != null)
//         {
//             Color c = parentImage.color;
//             c.a = 0f;
//             parentImage.color = c;
//         }

//         if (inputHandler == null)
//             Debug.Log("Input Handler for panel is null");
//     }

//     public void Init(QuestionPuzzle qp, AudioClip[] customClips = null)
//     {
//         CanvasManager.Instance.SetCanvasState(false);

//         puzzle = qp;
//         currentLine = 0;
//         dialogueClips = customClips;

//         canUseDialogue = PlayerPrefs.GetInt("districtNumber", 0) == 99;

//         questionPanel.SetActive(false);
//         dialoguePanel.SetActive(false);

//         if (canUseDialogue && dialogueLines.Length > 0)
//         {
//             dialoguePanel.SetActive(true);
//             dialogueText.text = dialogueLines[0];
//             PlayCurrentAudio();
//         }
//         else
//         {
//             ShowQuestion();
//         }
//     }

//     private void Update()
//     {
//         if (!canUseDialogue) return;

//         if (dialoguePanel.activeSelf && inputHandler.AttackTap)
//         {
//             if (!hasTappedThisFrame)
//             {
//                 hasTappedThisFrame = true;
//                 NextLine();
//             }
//         }
//         else
//         {
//             hasTappedThisFrame = false;
//         }
//     }

//     void NextLine()
//     {
//         currentLine++;

//         if (currentLine >= dialogueLines.Length)
//         {
//             if (audioSource != null)
//                 audioSource.Stop();

//             ShowQuestion();
//             return;
//         }

//         dialogueText.text = dialogueLines[currentLine];
//         PlayCurrentAudio();
//     }

//     void PlayCurrentAudio()
//     {
//         if (!canUseDialogue) return;
//         if (audioSource == null) return;

//         audioSource.Stop();

//         if (dialogueClips == null || dialogueClips.Length == 0) return;

//         if (currentLine < dialogueClips.Length && dialogueClips[currentLine] != null)
//         {
//             audioSource.clip = dialogueClips[currentLine];
//             audioSource.Play();
//         }
//     }

//     void ShowQuestion()
//     {
//         if (parentImage != null)
//         {
//             Color c = parentImage.color;
//             c.a = .6f;
//             parentImage.color = c;
//         }

//         dialoguePanel.SetActive(false);
//         questionPanel.SetActive(true);
//     }

//     public void Answer(bool value)
//     {
//         if (puzzle == null)
//         {
//             Debug.LogError("Puzzle reference is null!");
//             return;
//         }

//         puzzle.Answer(value);
//         CanvasManager.Instance.SetCanvasState(true);
//     }
// }
using UnityEngine;
using TMPro;

public class HackGameManager : MonoBehaviour
{

    [SerializeField] private Animator UIAnimations;
    private PlayerMovement player;
    public static HackGameManager Instance;

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    private bool gameEnded;
    private int totalCores;
    private int destroyedCores;
    private void Awake()
    {
        // Simple Singleton setup
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
    }

    public void RegisterCore()
    {
        totalCores++;
    }

    public void OnCoreDestroyed()
    {
        if (gameEnded) return;

        destroyedCores++;

        if (destroyedCores >= totalCores)
        {
            Win();
        }
    }

    private void Update()
    {
        if (gameEnded) return;

        timeLimit -= Time.deltaTime;
        timerText.text = $"Time Left: {Mathf.Ceil(timeLimit)}";

        if (timeLimit <= 0)
        {
            Lose();
        }
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;

        winPanel.SetActive(true);
        Time.timeScale = 1f;

        GameResultBus.Win();

        UIAnimations.SetTrigger("Close");

        Invoke(nameof(UnloadCurrentScene), 1f);
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;

        losePanel.SetActive(true);
        Time.timeScale = 1f;

        GameResultBus.Lose();

        Invoke(nameof(UnloadCurrentScene), 1f);
    }

    private void UnloadCurrentScene()
{
    if (player != null)
    {
        player.SetMovementState(true);
        player.isInPuzzle = false;
    }

    PlayerInputHandler input = FindAnyObjectByType<PlayerInputHandler>();

    if (input != null)
    {
        input.blockGameplayUIInput = false;
        input.EnableMenu();
        input.ClearUITaps();
    }

    SceneTransition transition = FindAnyObjectByType<SceneTransition>();

    if (transition != null)
    {
        string sceneName = gameObject.scene.name;
        transition.UnloadScene(sceneName);
    }
}
}
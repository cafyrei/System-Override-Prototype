using UnityEngine;
using TMPro;

public class HackGameManager : MonoBehaviour
{

    [SerializeField] private Animator UIAnimations;
    public static HackGameManager Instance;

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    public static System.Action OnMinigameWon;
    private bool gameEnded;
    private int totalCores;
    private int destroyedCores;
    private PlayerMovement player;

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

        OnMinigameWon?.Invoke();

        UIAnimations.SetTrigger("Close");
        Invoke(nameof(UnloadCurrentScene), 1f);
    }
    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;

        losePanel.SetActive(true);
        Time.timeScale = 0f;

        Invoke(nameof(UnloadCurrentScene), 1f);
    }

    private void UnloadCurrentScene()
    {
        player.SetMovementState(true);

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        if (transition != null)
        {
            string sceneName = gameObject.scene.name;
            transition.UnloadScene(sceneName);
        }
    }
}
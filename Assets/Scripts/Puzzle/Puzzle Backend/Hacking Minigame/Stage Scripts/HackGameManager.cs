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

        // UIAnimations.SetTrigger("Open");

        Time.timeScale = 1f;
        ObjectiveManager.Instance.NextObjective();

        if (player != null)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            player.SetMovementState(true);
        }

        UnloadCurrentScene();
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;

        // 1. UI and State Updates
        losePanel.SetActive(true);

        // WARNING: If you set this to 0f, ensure your Lose Menu UI buttons 
        // set Time.timeScale = 1f; when restarting!
        Time.timeScale = 0f;

        // 2. Unload scene LAST
        UnloadCurrentScene();
    }

    private void UnloadCurrentScene()
    {
        UIAnimations.SetTrigger("Close");

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        if (transition != null)
        {
            string sceneName = gameObject.scene.name;
            transition.UnloadScene(sceneName);
        }
    }
}
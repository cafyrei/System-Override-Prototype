using UnityEngine;
using TMPro;

public class HackGameManager : MonoBehaviour
{
    [SerializeField] private Animator UIAnimations;
    private PlayerMovement player;
    private PlayerInputHandler playerInput;
    public static HackGameManager Instance;

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject objPanel;

    [Header("Level Layout")]
    [SerializeField] private GameObject GameLayout;

    private bool gameEnded;
    private int totalCores;
    private int destroyedCores;
    private LevelManager levelManager;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        levelManager = FindAnyObjectByType<LevelManager>();

        GameObject found = null;
        try { found = GameObject.FindWithTag("LevelLayout"); } catch { found = null; }
        if (found != null) GameLayout = found;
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

        if (timerText != null)
        {
            timerText.text = $"Time Left: {Mathf.Ceil(timeLimit)}";
        }

        if (timeLimit <= 0)
        {
            Lose();
        }
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;

        if (winPanel != null) winPanel.SetActive(true);
        if (objPanel != null) objPanel.SetActive(false);

        Debug.Log("Win");

        GameResultBus.Win();

        if (GameLayout != null)
        {
            Destroy(GameLayout);
        }
        else
        {
            Debug.LogWarning("GameLayout is not assigned in HackGameManager.");
        }

        player.isInPuzzle = false;
        Time.timeScale = 1f;
        Invoke(nameof(UnloadCurrentScene), 1f);
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;

        if (losePanel != null) losePanel.SetActive(true);

        Time.timeScale = 1f;
        GameResultBus.Lose();

        if (levelManager != null)
        {
            levelManager.DestroyCurrentLayout();
        }
        else
        {
            Debug.LogWarning("LevelManager is not found in HackGameManager.");
        }

        Invoke(nameof(UnloadCurrentScene), 1f);
    }

    private void UnloadCurrentScene()
    {
        CanvasManager.Instance.SetCanvasState(true);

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
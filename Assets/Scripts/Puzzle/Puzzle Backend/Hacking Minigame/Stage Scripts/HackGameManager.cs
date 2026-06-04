using UnityEngine;
using TMPro;

public class HackGameManager : MonoBehaviour
{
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

    PlayerMovement player;

    private void Awake()
    {
        Instance = this;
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
        destroyedCores++;

        if (destroyedCores >= totalCores)
        {
            Win();
        }
    }


    private void Update()
    {
        Debug.Log("Registered Cores: " + totalCores + " Destroyed Cores: " + destroyedCores);  

        if (gameEnded)
            return;

        timeLimit -= Time.deltaTime;

        timerText.text =
            Mathf.Ceil(timeLimit).ToString();

        if (timeLimit <= 0)
        {
            Lose();
        }
    }

    public void Win()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        winPanel.SetActive(true);

        Time.timeScale = 1f;

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        string sceneName = gameObject.scene.name;
        transition.UnloadScene(sceneName);
        ObjectiveManager.Instance.NextObjective();

        if (player != null) {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            player.SetMovementState(true);
        }
    }

    public void Lose()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        losePanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
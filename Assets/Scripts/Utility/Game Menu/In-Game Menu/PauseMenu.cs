using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public enum PauseState
{
    None,
    Pause,
    Option,
    MainMenu,
    Quit,
    Map
}
public class PauseMenu : MonoBehaviour
{
    private PlayerInputHandler input;

    private SoundManager soundManager;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject quitPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject mapPanel;

    
    private ObjectiveTemplate objectiveTemplate;
    [Header("Map Components")]
    public TextMeshProUGUI objectiveName;
    public TextMeshProUGUI objectiveDescription;

    [Header("HUD")]
    [SerializeField] private GameObject playerUI;
    [SerializeField] private GameObject objectiveUI;

    [Header("Pause Camera")]
    [SerializeField] private CinemachineCamera pauseCam;

    private PauseState currentState = PauseState.None;

    private bool isPaused;

    void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        soundManager = GetComponent<SoundManager>();
    }

    void Start()
    {
        HideAllPanels();
        objectiveTemplate = FindAnyObjectByType<ObjectiveTemplate>();

        // objectiveName.text = objectiveTemplate.objectiveName;
        // objectiveDescription.text = objectiveTemplate.objectiveDescription;

    }

    void Update()
    {
        if (input.PauseTap)
        {
            HandlePauseInput();
            input.PauseTap = false;
        }

        if (input.MapTap)
        {
            HandleMapInput();
            input.MapTap = false;
        }

        if (input.EnterTap) {
            HandleEnterTap();
            input.EnterTap = false;
        }
    }


    private void HandlePauseInput()
    {
        // If map is open, ESC closes it
        if (currentState == PauseState.Map)
        {
            HideAllPanels();
            Resume();
            return;
        }
        if (!isPaused)
        {
            Pause(); return;
        }

        switch (currentState)
        {
            case PauseState.Pause:
                {
                    Resume();
                    soundManager.Save();
                    break;
                }
            case PauseState.Option:
            case PauseState.Quit:
            case PauseState.MainMenu:
                {
                    OpenPause(); break;
                }
            case PauseState.Map:
                {
                    Resume(); break;
                }
        }
    }

    public void HandleMapInput()
    {
        // If map is already open, close it
        if (currentState == PauseState.Map)
        {
            Resume(); return;
        }

        // Prevent opening map while inside pause menu
        if (isPaused)
            return;

        isPaused = true;

        OpenMap();

        playerUI.SetActive(false);
        objectiveUI.SetActive(false);

        pauseCam.Priority = 100;

        SetCursor(true);

        StartCoroutine(PauseDelay());
    }

    public void HandleEnterTap()
    {
        switch(currentState)
        {
            case PauseState.MainMenu:
                {
                    // Currently doesnt work if game starts at stage 1, game should be started from main menu to work
                    LoadingScreen.Instance.SwitchToScene("Main_Menu"); break;
                }
            case PauseState.Quit:
                {
                    QuitGame(); break;
                }
        }
    }
    // =========================================================
    // PAUSE / RESUME
    // =========================================================

    public void Pause()
    {
        isPaused = true;

        pauseCam.Priority = 100;

        pausePanel.SetActive(true);

        playerUI.SetActive(false);
        objectiveUI.SetActive(false);

        SetCursor(true);

        StartCoroutine(PauseDelay());

        currentState = PauseState.Pause;
    }

    public void Resume()
    {
        isPaused = false;

        currentState = PauseState.None;

        pauseCam.Priority = 0;

        HideAllPanels();

        playerUI.SetActive(true);
        objectiveUI.SetActive(true);

        SetCursor(false);

        Time.timeScale = 1f;
    }

    IEnumerator PauseDelay()
    {
        yield return new WaitForSecondsRealtime(0.15f);

        Time.timeScale = 0f;
    }

    // =========================================================
    // PANEL MANAGEMENT
    // =========================================================

    public void OpenPause()
    {
        HideAllPanels();
        currentState = PauseState.Pause;
        pausePanel.SetActive(true);
    }
    public void OpenOptions()
    {
        HideAllPanels();
        currentState = PauseState.Option;
        optionsPanel.SetActive(true);
    }
    public void OpenQuitPrompt()
    {
        HideAllPanels();
        currentState = PauseState.Quit;
        quitPanel.SetActive(true);
    }

    public void OpenMainMenuPrompt()
    {
        HideAllPanels();
        currentState = PauseState.MainMenu;
        mainMenuPanel.SetActive(true);
    }

    public void OpenMap()
    {
        HideAllPanels();
        currentState = PauseState.Map;
        mapPanel.SetActive(true);
    }



    void HideAllPanels()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        quitPanel.SetActive(false);
        mainMenuPanel.SetActive(false);
        mapPanel.SetActive(false);
    }

    // =========================================================
    // BUTTON FUNCTIONS
    // =========================================================

    public void QuitGame() => Application.Quit();

    // public void LoadMainMenu()
    // {
    //     Time.timeScale = 1f;

    //     // SceneManager.LoadScene("MainMenu");
    // }

    // =========================================================
    // UTILITIES
    // =========================================================

    void SetCursor(bool visible)
    {
        Cursor.visible = visible;

        Cursor.lockState = visible
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }
}
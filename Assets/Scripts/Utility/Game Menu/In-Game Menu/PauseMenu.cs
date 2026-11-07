using Unity.Cinemachine;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum PauseState
{
    None, Pause, Option, MainMenu, Quit, Map, Codex
}
public class PauseMenu : MonoBehaviour
{
    private PlayerInputHandler input;
    private PlayerMovement player;

    private SoundManager soundManager;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject quitPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private GameObject codexPanel;

    
    [Header("Map Components")]
    [SerializeField] private TextMeshProUGUI objectiveName;
    [SerializeField] private TextMeshProUGUI objectiveDescription;
    private ObjectiveData currentObjective;

    [Header("HUD")]
    [SerializeField] private GameObject playerUI;
    [SerializeField] private GameObject objectiveUI;
    [SerializeField] private GameObject progressBar;

    [Header("Pause Camera")]
    [SerializeField] private CinemachineCamera pauseCam;

    [Header("Skip Button Reference")]
    [SerializeField] Button skipButton;

    private PauseState currentState = PauseState.None;

    private bool isPaused;

    void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        player = GetComponent<PlayerMovement>();
    }

    void Start()
    {
        HideAllPanels();

        if (ObjectiveManager.Instance != null)
        {
            currentObjective = ObjectiveManager.Instance.CurrentObjective;
        }

        soundManager = FindAnyObjectByType<SoundManager>();
    }

    private void OnEnable()
    {
    ObjectiveManager.OnObjectiveChanged += HandleObjectiveChanged;
    }

    private void OnDisable()
    {
    ObjectiveManager.OnObjectiveChanged -= HandleObjectiveChanged;
    }

    void Update()
    {

        if(input.IsTypingInTextBox() || input.blockGameplayUIInput || player.isInPuzzle) 
        {
            input.MapTap = false;
            input.PauseTap = false;
            input.CodexTap = false;
            input.EnterTap = false;
            return;
        }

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

        if (input.CodexTap)
        {
            HandleCodexInput();
            input.CodexTap = false;
        }

        if (input.EnterTap) {
            HandleEnterTap();
            input.EnterTap = false;
        }
    }


    private void HandlePauseInput()
    {
        if (!isPaused)
        {
            Pause(); return;
        }

        switch (currentState)
        {
            case PauseState.Pause:
                {
                    Resume();
                    // soundManager.Save();
                    break;
                }
            case PauseState.Option:
            case PauseState.Quit:
            case PauseState.MainMenu:
                {
                    OpenPause(); break;
                }
            case PauseState.Codex:
            case PauseState.Map:
                {
                    Resume(); break;
                }
        }
    }

        public void HandleMapInput()
    {
        if (currentState == PauseState.Map)
        {
            Resume();
            return;
        }

        EnterPausedMode();
        OpenMap();
    }

   public void HandleCodexInput()
    {
        if (currentState == PauseState.Codex)
        {
            Resume();
            return;
        }

        EnterPausedMode();
        OpenCodex();
    }

    public void HandleEnterTap()
    {
        switch(currentState)
        {
            case PauseState.MainMenu:
                {
                    // Currently doesnt work if game starts at stage 1, game should be started from main menu to work
                    //LoadingScreen.Instance.SwitchToScene("Main-Menu-Rework"); break; // Use for actual game
                    SceneManager.LoadScene("Main-Menu-Rework"); break; // Use for testing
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
        currentState = PauseState.Pause;

        pauseCam.Priority = 100;

        HideAllPanels();
        pausePanel.SetActive(true);

        playerUI.SetActive(false);

        if (objectiveUI != null)
        {
            objectiveUI.SetActive(false);
        }

        if (progressBar != null)
        {
            progressBar.SetActive(false);
        }

        player.SetMovementState(false, 0f);
    }

    public void Resume()
    {
        isPaused = false;

        currentState = PauseState.None;

        pauseCam.Priority = 0;

        HideAllPanels();

        playerUI.SetActive(true);

        if (objectiveUI != null)
        {
            objectiveUI.SetActive(true);
        }
        if (progressBar != null)
        {
            progressBar.SetActive(false);
        }

        // SetCursor(false);
        player.SetMovementState(true);

        // Time.timeScale = 1f;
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

        RefreshMapObjectiveText();

        mapPanel.SetActive(true);
    }

    public void OpenCodex()
    {
        HideAllPanels();
        currentState = PauseState.Codex;
        codexPanel.SetActive(true);
    }



    void HideAllPanels()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        quitPanel.SetActive(false);
        mainMenuPanel.SetActive(false);
        mapPanel.SetActive(false);
        codexPanel.SetActive(false);
    }

    private void HandleObjectiveChanged(ObjectiveData objective)
    {
        currentObjective = objective;

        if (currentState == PauseState.Map)
        {
            RefreshMapObjectiveText();
        }
    }

    private void RefreshMapObjectiveText()
    {
        if (currentObjective == null)
        {
            objectiveName.text = "";
            objectiveDescription.text = "";
            return;
        }

        objectiveName.text = currentObjective.objectiveName;

        string description = currentObjective.objectiveDescription;

        if (currentObjective.targetProgress > 0)
        {
            description += $"\n\nPROGRESS: {currentObjective.currentProgress}/{currentObjective.targetProgress}";
        }

        objectiveDescription.text = description;
    }

    private void EnterPausedMode()
    {
        isPaused = true;

        playerUI.SetActive(false);
        
        if (objectiveUI != null)
        {
            objectiveUI.SetActive(false);
        }
        if (progressBar != null)
        {
            progressBar.SetActive(false);
        }

        pauseCam.Priority = 100;

        player.SetMovementState(false);
    }

    // =========================================================
    // BUTTON FUNCTIONS
    // =========================================================

    public void QuitGame()
    {
        PlayerPrefs.DeleteAll(); // FOR DATA GATHERING
        Application.Quit();
    } 

    public void SkipButton() 
    {

        int districtNumber = PlayerPrefs.GetInt("districtNumber");
        // If last district
        if (districtNumber >= 3)
        {
            skipButton.interactable = false;
            return;
        }
        
        districtNumber++;
        PlayerPrefs.SetInt("districtNumber", districtNumber);
        PlayerPrefs.Save();
        LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
    }
}
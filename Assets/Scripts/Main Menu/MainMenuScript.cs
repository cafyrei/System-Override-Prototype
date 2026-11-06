using UnityEngine;
using UnityEngine.UI;
public enum MenuState
{
    MAINMENU, LEARN, OPTION, HOWTOPLAY, INSIDELEARN, STAGES
}
// THIS IS THE MAIN SCRIPT FOR MAIN MENU, THIS CONTAINS ALL THE BUTTON FUNCTIONS INSIDE THE MAIN MENU
public class MainMenuScript : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject optionPanel;
    [SerializeField] GameObject howToPlayPanel;
    [SerializeField] GameObject learnPanel;
    [SerializeField] GameObject stagesPanel;

    [Header("Learn Panels")]
    [SerializeField] GameObject fundamentalsPanel;
    [SerializeField] GameObject gameProgrammingPanel;
    [SerializeField] GameObject learnButtons;

    [Header("Stage Button (LOCKED if player has not finished the game)")] 
    [SerializeField] Button stageButton;

    MenuState currentState;

    PlayerInputHandler input;

    [Header("Animation")]
    [SerializeField] GameObject BTNPrefab;
    Animator BTNAnimator;

    [Header("Game Logo")]
    [SerializeField] GameObject gameLogo;

    void Start ()
    {
        input = FindAnyObjectByType<PlayerInputHandler>();
        BTNAnimator = BTNPrefab.GetComponent<Animator>();

        if (!PlayerPrefs.HasKey("districtNumber"))
        {
            PlayerPrefs.SetInt("districtNumber", 0);
        }

        if (!PlayerPrefs.HasKey("hasFinishedTheGame"))
        {
            PlayerPrefs.SetInt("hasFinishedTheGame", 0);
        }

        OpenMainMenu();
        RefreshStageButton();
    }

    void Update()
    {
        if (input != null && input.PauseTap)
        {
            HandleESCInput();
            input.PauseTap = false;
        }
    }

    public void StartGame()
    {
        CloseAllPanels();

        // if player has not finished tutorial stage first
        int districtNumber = PlayerPrefs.GetInt("districtNumber");
        if (districtNumber <= 0)
        {
            LoadingScreen.Instance.SwitchToScene("Tutorial Stage 1");
            return;
        }

        LoadingScreen.Instance.SwitchToScene($"District-{districtNumber}");
    }

#region ButtonFunctions
    public void PlayTutorial()
    {
        CloseAllPanels();
        LoadingScreen.Instance.SwitchToScene("Tutorial Stage 1");
    }

    public void Learn()
    {
        CloseAllPanels();
        learnPanel.SetActive(true);
        learnButtons.SetActive(true);
        currentState = MenuState.LEARN;
    }

    public void Stages()
    {
        OpenPanel(stagesPanel, MenuState.STAGES);
        RefreshStageButton();
    }

    public void Options()
    {
        OpenPanel(optionPanel, MenuState.OPTION);
    }

    public void HowToPlay()
    {
        OpenPanel(howToPlayPanel, MenuState.HOWTOPLAY);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // LEVELS
    public void PlayStage1() => PlayStage(1);

    public void PlayStage2() => PlayStage(2);

    public void PlayStage3() => PlayStage(3);

void PlayStage(int districtNumber)
{
    Debug.Log("PlayStage called: " + districtNumber);

    PlayerPrefs.SetInt("districtNumber", districtNumber);
    PlayerPrefs.Save();

    Debug.Log("LoadingScreen: " + LoadingScreen.Instance);

    if (LoadingScreen.Instance == null)
    {
        Debug.LogError("LoadingScreen Singleton is NULL!");
        return;
    }

    LoadingScreen.Instance.SwitchToScene($"District-{districtNumber}");
}

#endregion

#region ScriptFunctions
    public void CloseAllPanels()
    {
        mainMenuPanel.SetActive(false);
        optionPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        learnPanel.SetActive(false);
        fundamentalsPanel.SetActive(false);
        gameProgrammingPanel.SetActive(false);
        stagesPanel.SetActive(false);
        learnButtons.SetActive(false);
    }

    void OpenPanel(GameObject panel, MenuState state)
    {
        CloseAllPanels();
        panel.SetActive(true);

        currentState = state;
    }

    void RefreshStageButton()
    {
        stageButton.interactable = PlayerPrefs.GetInt("hasFinishedTheGame") == 0; // FOR DEMO ONLY, THIS SHOULD BE SET TO ON (1)
    }

    void HandleESCInput()
    {
        switch (currentState)
        {
            case MenuState.OPTION:
            case MenuState.HOWTOPLAY:
            case MenuState.LEARN:
            case MenuState.STAGES:
                OpenMainMenu();
                break;

            case MenuState.INSIDELEARN:
                Learn();
                break;
        }
    }

    public void OpenMainMenu()
    {
        OpenPanel(mainMenuPanel, MenuState.MAINMENU);
        gameLogo.SetActive(true);
    }
#endregion

#region LearnPanelFunctions
    public void OpenFundamentals()
    {
        OpenLearnTopic(fundamentalsPanel);
    }

    public void OpenGameProgramming()
    {
        OpenLearnTopic(gameProgrammingPanel);
    }

    void OpenLearnTopic(GameObject topicPanel)
    {
        CloseAllPanels();
        learnPanel.SetActive(true);
        topicPanel.SetActive(true);
        learnButtons.SetActive(true);
        currentState = MenuState.INSIDELEARN;
    }

    public void OpenWebsite() => Application.OpenURL("https://system-override.kesug.com/?fbclid=IwY2xjawSP8qZleHRuA2FlbQIxMQBzcnRjBmFwcF9pZAEwAAEeqFu8_gvXQbit_SlO5eZ44X__KfNJE0xfoR2TiuHsfdVMYygxPK3_-8L4Ra0_aem_se4m4HmEBTu0hmEEQRyOyg&i=1");
#endregion
}
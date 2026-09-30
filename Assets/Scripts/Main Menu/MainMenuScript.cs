using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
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

    [Header("Stage Button")] 
    [SerializeField] Button stageButton;

    MenuState currentState;

    PlayerInputHandler input;

    void Awake ()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    void Start ()
    {
        input = FindAnyObjectByType<PlayerInputHandler>();

        CloseAllPanels();
        mainMenuPanel.SetActive(true);

        if (!PlayerPrefs.HasKey("districtNumber"))
        {
            PlayerPrefs.SetInt("districtNumber", 0);
        }

        if (PlayerPrefs.HasKey("hasFinishedTheGame")) {
            PlayerPrefs.SetInt("hasFinishedTheGame", 0);
        }


        currentState = MenuState.MAINMENU;
    }

    void Update()
    {
        if (input.PauseTap)
        {
            HandleESCInput();
            input.PauseTap = false;
        }

        if (PlayerPrefs.GetInt("hasFinishedTheGame") == 1)
        {
            stageButton.interactable = true;
        }
        else
        {
            stageButton.interactable = false;
        }

        Debug.Log(currentState);

    }

    public void StartGame()
    {
        CloseAllPanels();

        // if player has not finished tutorial stage first
        if (PlayerPrefs.GetInt("districtNumber") <= 0)
        {
            LoadingScreen.Instance.SwitchToScene("Tutorial Stage 1");
            return;
        }
            

        LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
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
        CloseAllPanels();
        stagesPanel.SetActive(true);
        currentState = MenuState.STAGES;
    }

    public void Options()
    {
        CloseAllPanels();
        optionPanel.SetActive(true);
        currentState = MenuState.OPTION;
    }

    public void HowToPlay()
    {
        CloseAllPanels();
        howToPlayPanel.SetActive(true);
        currentState = MenuState.HOWTOPLAY;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // LEVELS
    public void PlayStage1()
    {
        PlayerPrefs.SetInt("districtNumber", 1);
        PlayerPrefs.Save();
        LoadingScreen.Instance.SwitchToScene("District-1"); return;
    }

    public void PlayStage2()
    {
        PlayerPrefs.SetInt("districtNumber", 2);
        PlayerPrefs.Save();
        LoadingScreen.Instance.SwitchToScene("District-2"); return;
    }

    public void PlayStage3()
    {
        PlayerPrefs.SetInt("districtNumber", 3);
        PlayerPrefs.Save();
        LoadingScreen.Instance.SwitchToScene("District-3"); return;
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
        CloseAllPanels();
        mainMenuPanel.SetActive(true);
    }
#endregion

#region LearnPanelFunctions
    public void OpenFundamentals()
    {
        CloseAllPanels();
        learnPanel.SetActive(true);
        fundamentalsPanel.SetActive(true);
        currentState = MenuState.INSIDELEARN;
    }

    public void OpenGameProgramming()
    {
        CloseAllPanels();
        learnPanel.SetActive(true);
        gameProgrammingPanel.SetActive(true);
        currentState = MenuState.INSIDELEARN;
    }

    public void OpenWebsite() => Application.OpenURL("https://system-override.kesug.com/?fbclid=IwY2xjawSP8qZleHRuA2FlbQIxMQBzcnRjBmFwcF9pZAEwAAEeqFu8_gvXQbit_SlO5eZ44X__KfNJE0xfoR2TiuHsfdVMYygxPK3_-8L4Ra0_aem_se4m4HmEBTu0hmEEQRyOyg&i=1");
#endregion

#region Sound Functions

    public void PlayHoverSound() => SoundManager.PlaySound(SoundType.BTN_HOVER);

    public void PlayClickSound() => SoundManager.PlaySound(SoundType.BTN_CLICK);
#endregion
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public enum MenuState
{
    MAINMENU, LEARN, OPTION, HOWTOPLAY, INSIDELEARN
}
// THIS IS THE MAIN SCRIPT FOR MAIN MENU, THIS CONTAINS ALL THE BUTTON FUNCTIONS INSIDE THE MAIN MENU
public class MainMenuScript : MonoBehaviour
{
    [Header("Menu Panels")] 
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject optionPanel;
    [SerializeField] GameObject howToPlayPanel;
    [SerializeField] GameObject learnPanel;

    [Header("Learn Panels")]
    [SerializeField] GameObject fundamentalsPanel;
    [SerializeField] GameObject gameProgrammingPanel;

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

        currentState = MenuState.MAINMENU;
    }

    void Update()
    {
        if (input.PauseTap)
        {
            HandleESCInput();
            input.PauseTap = false;
        }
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
        currentState = MenuState.LEARN;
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
    }

    void HandleESCInput()
    {
        switch (currentState)
        {
            case MenuState.OPTION:
            case MenuState.HOWTOPLAY:
            case MenuState.LEARN:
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

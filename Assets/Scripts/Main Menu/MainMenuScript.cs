using UnityEngine;
using UnityEngine.SceneManagement;


// THIS IS THE MAIN SCRIPT FOR MAIN MENU, THIS CONTAINS ALL THE BUTTON FUNCTIONS INSIDE THE MAIN MENU
public class MainMenuScript : MonoBehaviour
{
    [Header("Menu Panels")] 
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject optionPanel;

    void Start ()
    {
        CloseAllPanels();
        mainMenuPanel.SetActive(true);

        if (!PlayerPrefs.HasKey("stageNumber"))
        {
            PlayerPrefs.SetInt("stageNumber", 0);
        }
    }
    public void StartGame()
    {
        // if player has not finished tutorial stage first
        if (PlayerPrefs.GetFloat("stageNumber") > 0)
        {
            
        }
    }

    public void PlayTutorial()
    {
        CloseAllPanels();
        LoadingScreen.Instance.SwitchToScene("Tutorial Stage 1");
    }

    public void Learn()
    {
        
    }

    public void Options()
    {
        CloseAllPanels();
        optionPanel.SetActive(true);
    }

    public void HowToPlay()
    {
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void CloseAllPanels()
    {
        mainMenuPanel.SetActive(false);
        optionPanel.SetActive(false);
    }
}

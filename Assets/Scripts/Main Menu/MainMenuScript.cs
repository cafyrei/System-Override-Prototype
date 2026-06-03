using UnityEngine;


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
    }
    public void StartGame()
    {
        
    }

    public void PlayTutorial()
    {
        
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

using UnityEngine;

public class InteractionUIManager : MonoBehaviour
{
    public GameObject interactUI;
    public GameObject problemUI;
    public GameObject puzzleUI;
    void Start()
    {
        
    }

    public void ShowInteractUI()
    {
        SetAllFalse();
        interactUI.SetActive(true);
    }

    public void ShowProblemUI()
    {
        SetAllFalse();
        problemUI.SetActive(true);
    }

    public void ShowPuzzleUI()
    {
        SetAllFalse();
        puzzleUI.SetActive(true);
    }

    public void SetAllFalse()
    {
        interactUI.SetActive(false);
        problemUI.SetActive(false);
        puzzleUI.SetActive(false);
    }
}

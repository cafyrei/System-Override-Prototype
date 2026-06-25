using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SildingChipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] TextMeshProUGUI progressText;
    PlayerMovement player;
    SceneTransition transition;
    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        transition = FindAnyObjectByType<SceneTransition>();
    }

    // Update is called once per frame
    void Update()
    {
        if (slider.value == 1)
        {
            resultText.color = Color.green;
            resultText.text = "SUCCESS";
            slider.interactable = false;
            PuzzleFinished();
        }
        else
        {
            resultText.color = Color.red;
            resultText.text = "OFFLINE";
        }

        progressText.text = "Progress: " + Mathf.RoundToInt(slider.value * 100) + "%";
    }
    
    public void PuzzleFinished()
    {
        GameResultBus.Win();
        CanvasManager.Instance.SetCanvasState(true);
        player.SetMovementState(true);
        player.isInPuzzle = false;

        string sceneName = gameObject.scene.name;
        transition.UnloadScene(sceneName);
    }
}



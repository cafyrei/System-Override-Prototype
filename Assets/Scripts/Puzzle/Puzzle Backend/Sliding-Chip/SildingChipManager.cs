using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SildingChipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI progressText;

    private PlayerMovement player;
    private SceneTransition transition;
    private bool isPuzzleFinished = false;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>(FindObjectsInactive.Include);
        transition = FindAnyObjectByType<SceneTransition>(FindObjectsInactive.Include);
    }

    private void Update()
    {
        if (isPuzzleFinished) return;

        if (progressText != null)
        {
            progressText.text = "Progress: " + Mathf.RoundToInt(slider.normalizedValue * 100) + "%";
        }

        if (slider.normalizedValue >= 0.99f)
        {
            if (resultText != null)
            {
                resultText.color = Color.green;
                resultText.text = "SUCCESS";
            }

            if (slider != null)
            {
                slider.interactable = false;
            }

            PuzzleFinished();
        }
        else
        {
            if (resultText != null)
            {
                resultText.color = Color.red;
                resultText.text = "OFFLINE";
            }
        }
    }

    public void PuzzleFinished()
    {
        if (isPuzzleFinished) return;

        // Set this immediately so Update cannot call this repeatedly.
        isPuzzleFinished = true;

        Debug.Log("Sliding chip puzzle finished.");

        // Do NOT call GameResultBus.Win().
        // This puzzle should not advance the objective.

        if (!string.IsNullOrEmpty(PuzzleSession.doorToOpenID))
        {
            DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
        }
        else
        {
            Debug.LogWarning("PuzzleSession.doorToOpenID is empty.");
        }

        if (CanvasManager.Instance != null)
        {
            CanvasManager.Instance.SetCanvasState(true);
        }
        else
        {
            Debug.LogWarning("CanvasManager.Instance is null.");
        }

        if (player != null)
        {
            player.SetMovementState(true);
            player.isInPuzzle = false;
        }
        else
        {
            Debug.LogWarning("PlayerMovement not found.");
        }

        string sceneName = gameObject.scene.name;
        Debug.Log("Unloading puzzle scene: " + sceneName);

        if (transition != null)
        {
            transition.UnloadScene(sceneName);

            if (gameObject.scene.isLoaded)
            {
                Debug.LogWarning("Scene " + sceneName + " is still loaded after transition.UnloadScene().");
                SceneManager.UnloadSceneAsync(sceneName);
            }
        }
        else
        {
            Debug.LogWarning("SceneTransition not found. Using fallback unload.");
            SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
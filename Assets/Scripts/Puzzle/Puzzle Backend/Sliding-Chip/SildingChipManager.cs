using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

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
        isPuzzleFinished = true;


        if (!string.IsNullOrEmpty(PuzzleSession.doorToOpenID))
        {
            DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
        }
        if (CanvasManager.Instance != null)
        {
            CanvasManager.Instance.SetCanvasState(true);
        }

        if (player != null)
        {
            player.SetMovementState(true);
            player.isInPuzzle = false;
        }

        string sceneName = gameObject.scene.name;

        StartCoroutine(UnloadSceneAsync(sceneName));
    }

    IEnumerator UnloadSceneAsync(string sceneName)
    {
        yield return new WaitForSecondsRealtime(1f);

        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
        
        while (!asyncUnload.isDone)
        {
            yield return null;
        }
    }
}
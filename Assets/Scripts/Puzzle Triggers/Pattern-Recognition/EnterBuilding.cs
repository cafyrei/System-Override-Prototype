using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBuilding : MonoBehaviour
{
    private bool isLoading = false;
    [SerializeField] private string puzzleSceneName = "Tutorial-Pattern_Recognition_MiniGame";

    PlayerMovement playerMovement;

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isLoading) return;

        isLoading = true;

        playerMovement = other.GetComponent<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.SetMovementState(false);
        }
        else
        {
            Debug.LogWarning("PlayerMovement component not found on player object.");
        }

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        if (transition == null)
        {
            Debug.LogError("SceneTransition not found!");
            isLoading = false;
            return;
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        PuzzleStatus.IsPuzzleCleared = false;

        transition.LoadScene(puzzleSceneName);
    }

    private void OnSceneUnloaded(Scene unloadedScene)
    {
        if (unloadedScene.name == puzzleSceneName)
        {
            if (PuzzleStatus.IsPuzzleCleared)
            {
                Debug.Log("Challenge completed! Player can now enter the building.");

                PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.SetMovementState(true);
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }

                this.enabled = false;
                GetComponent<Collider>().enabled = false;
            }
            else
            {
                Debug.Log("Challenge not completed. Player can try again.");
                isLoading = false;
            }
        }
    }
}
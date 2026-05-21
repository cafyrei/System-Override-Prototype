using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBuilding : MonoBehaviour
{
    private bool isLoading = false;
    [Header("Settings")]
    [SerializeField] private string puzzleSceneName = "Tutorial-Pattern_Recognition_MiniGame";
    [SerializeField] private string buildingID = "Building1";

    private static string activeBuildingID;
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

        activeBuildingID = buildingID;

        transition.LoadScene(puzzleSceneName);
    }

    private void OnSceneUnloaded(Scene unloadedScene)
    {
        if (unloadedScene.name != puzzleSceneName)
            return;

        if (buildingID != activeBuildingID)
            return;


        if (PuzzleStatus.ClearedPuzzles.Contains(buildingID))
        {
            Debug.Log("Challenge completed! Player can now enter the building.");

            PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();
            if (playerMovement != null)
                playerMovement.SetMovementState(true);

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
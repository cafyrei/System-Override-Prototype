using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBuilding : MonoBehaviour, InteractInterface
{
    private bool isLoading = false;
    [Header("Settings")]
    [SerializeField] private string puzzleSceneName = "Tutorial-Pattern_Recognition_MiniGame";
    [SerializeField] private string buildingID;

    [Header("Camera")]
    [SerializeField] new GameObject camera;

    [Header("Gate")]
    // [SerializeField] GameObject gate;
    // [SerializeField] Material gateMaterial;
    [SerializeField] private string doorToOpenID;

    public static string activeBuildingID;
    PlayerMovement playerMovement;

    public bool hasInteractedWith => isDone;
    public bool isDone;

    void Start()
    {
        // Initialize Gate color to Red to signify locked state
        // gateMaterial.color = Color.red;
    }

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
        if (this.enabled == false) return;
        if (!other.CompareTag("Player") || isLoading) return;

        PuzzleSession.doorToOpenID = doorToOpenID;

        // Free the mouse
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable the main camera from actual scene, then turns it back on later
        camera.SetActive(false);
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

            // Activate camera again as player goes back to main world
            camera.SetActive(true);
            DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
            ObjectiveManager.Instance.NextObjective();
            isDone = true;

            // lock the mouse
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Debug.Log("Challenge not completed. Player can try again.");
            isLoading = false;
        }

        gameObject.SetActive(false);
    }
}
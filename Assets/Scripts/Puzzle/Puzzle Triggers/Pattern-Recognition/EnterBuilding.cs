// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class EnterBuilding : MonoBehaviour, InteractInterface
// {
//     private bool isLoading = false;
//     [Header("Settings")]
//     [SerializeField] private string puzzleSceneName = "Tutorial-Pattern_Recognition_MiniGame";
//     [SerializeField] private string buildingID;

//     [Header("Camera")]
//     [SerializeField] new GameObject camera;

//     [Header("Gate")]
//     // [SerializeField] GameObject gate;
//     // [SerializeField] Material gateMaterial;
//     [SerializeField] private string doorToOpenID;

//     public static string activeBuildingID;
//     PlayerMovement playerMovement;
//     public bool hasInteractedWith => isDone;
//     public bool isDone;

//     private void OnEnable()
//     {
//         SceneManager.sceneUnloaded += OnSceneUnloaded;
//     }

//     private void OnDisable()
//     {
//         SceneManager.sceneUnloaded -= OnSceneUnloaded;
//     }
//     private void OnTriggerEnter(Collider other)
//     {
//         if (this.enabled == false) return;
//         if (!other.CompareTag("Player") || isLoading) return;

//         PuzzleSession.doorToOpenID = doorToOpenID;

//         // Disable the main camera from actual scene, then turns it back on later
//         camera.SetActive(false);
//         isLoading = true;

//         playerMovement = other.GetComponent<PlayerMovement>();

//         if (playerMovement != null)
//         {
//             playerMovement.SetMovementState(false);
//             playerMovement.isInPuzzle = true;
//             Time.timeScale = 1f;
//         }


//         SceneTransition transition = FindAnyObjectByType<SceneTransition>();
//         if (transition == null)
//         {
//             isLoading = false;
//             return;
//         }

//         activeBuildingID = buildingID;

//         transition.LoadScene(puzzleSceneName);
//     }

//     private void OnSceneUnloaded(Scene unloadedScene)
//     {
//         if (unloadedScene.name != puzzleSceneName)
//             return;

//         if (buildingID != activeBuildingID)
//             return;


//         if (PuzzleStatus.ClearedPuzzles.Contains(buildingID))
//         {

//             PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();
//             if (playerMovement != null)
//             {
//                 playerMovement.SetMovementState(true);
//                 playerMovement.isInPuzzle = false;
//             }


//             this.enabled = false;
//             GetComponent<Collider>().enabled = false;

//             camera.SetActive(true);
//             DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);
//             ObjectiveManager.Instance.NextObjective();
//             isDone = true;

//             gameObject.SetActive(false);
//         }
//         else
//         {
//             isLoading = false;
//         }
//     }
// }

using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterBuilding : MonoBehaviour, InteractInterface
{
    private bool isLoading = false;

    [Header("Settings")]
    [SerializeField] private string puzzleSceneName = "Tutorial-Pattern_Recognition_MiniGame";
    [SerializeField] private string buildingID;

    [Header("Camera")]
    [SerializeField] private new GameObject camera;

    [Header("Gate")]
    [SerializeField] private string doorToOpenID;

    public static string activeBuildingID;

    private PlayerMovement playerMovement;

    public bool hasInteractedWith => isDone;
    public bool isDone;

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
        if (!enabled) return;
        if (isDone) return;
        if (isLoading) return;
        if (!other.CompareTag("Player")) return;

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();

        if (transition == null)
        {
            Debug.LogWarning("No SceneTransition found in the scene.");
            return;
        }

        playerMovement = other.GetComponent<PlayerMovement>();

        isLoading = true;
        activeBuildingID = buildingID;
        PuzzleSession.doorToOpenID = doorToOpenID;

        if (camera != null)
            camera.SetActive(false);

        if (playerMovement != null)
        {
            playerMovement.SetMovementState(false);
            playerMovement.isInPuzzle = true;
            CanvasManager.Instance.SetCanvasState(false);
        }

        Time.timeScale = 1f;

        transition.LoadScene(puzzleSceneName);
    }

    private void OnSceneUnloaded(Scene unloadedScene)
    {
        if (unloadedScene.name != puzzleSceneName)
            return;

        if (buildingID != activeBuildingID)
            return;

        RestoreWorldState();

        if (PuzzleStatus.ClearedPuzzles.Contains(buildingID))
        {
            CompleteBuildingObjective();
        }
        else
        {
            isLoading = false;
        }
    }

    private void RestoreWorldState()
    {
        isLoading = false;

        if (camera != null)
            camera.SetActive(true);

        if (playerMovement == null)
            playerMovement = FindAnyObjectByType<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.SetMovementState(true);
            playerMovement.isInPuzzle = false;
            CanvasManager.Instance.SetCanvasState(true);
        }

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();

        if (transition != null)
        {
            transition.SetWorldCanvasState(true);
        }
    }

    private void CompleteBuildingObjective()
    {
        isDone = true;

        Collider col = GetComponent<Collider>();

        if (col != null)
            col.enabled = false;

        DoorRegistry.OpenDoor(PuzzleSession.doorToOpenID);

        if (ObjectiveManager.Instance != null)
            ObjectiveManager.Instance.NextObjective();

        activeBuildingID = null;

        CanvasManager.Instance.SetCanvasState(true);

        gameObject.SetActive(false);
    }
}
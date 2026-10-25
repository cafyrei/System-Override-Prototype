using UnityEngine;

public class PuzzleInteract : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] private string puzzleSceneName;
    [SerializeField] private string doorToOpenID;

    [Header("Puzzle Type")]
    [SerializeField] private bool isFinalPuzzle;

    public bool hasInteractedWith => isDone;
    public bool isDone;
    public bool alreadyClicked = false;

    public void Interact()
    {
        if (this.enabled == false) return;
        if (alreadyClicked) return;

        alreadyClicked = true;
        
        if (isDone)
        {
            Debug.Log($"The puzzle for scene '{puzzleSceneName}' has already been completed!");
            return;
        }

        PuzzleSession.doorToOpenID = doorToOpenID;
        PuzzleSession.isFinalPuzzle = isFinalPuzzle;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

        if (player != null)
        {
            player.SetMovementState(false);
            player.isInPuzzle = true;
            alreadyClicked = false;
        }

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();

        CanvasManager.Instance.SetCanvasState(false);

        if (transition != null)
        {
            transition.LoadScene(puzzleSceneName);
        }
    }

    public void MarkAsCompleted()
    {
        isDone = true;
        Debug.Log($"Puzzle {puzzleSceneName} marked as completed successfully.");
        CanvasManager.Instance.SetCanvasState(true);
    }
}
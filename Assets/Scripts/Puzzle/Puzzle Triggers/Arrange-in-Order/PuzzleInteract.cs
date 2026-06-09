using System;
using UnityEngine;

public class PuzzleInteract : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] private string puzzleSceneName;
    [SerializeField] private string doorToOpenID;

    public bool hasInteractedWith => isDone;
    public bool isDone; 
    public void Interact()
    {
        if (this.enabled == false) return;
        
        if (isDone)
        {
            Debug.Log($"The puzzle for scene '{puzzleSceneName}' has already been completed!");
            return;
        }

        PuzzleSession.doorToOpenID = doorToOpenID;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.SetMovementState(false);
        }

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();
        if (transition != null)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            
            transition.LoadScene(puzzleSceneName);
        }
    }

    public void MarkAsCompleted()
    {
        isDone = true;
        Debug.Log($"Puzzle {puzzleSceneName} marked as completed successfully.");
    }
}
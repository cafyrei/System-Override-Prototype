using System;
using UnityEngine;

public class PuzzleInteract : MonoBehaviour, IInteractable
{
    [SerializeField] private string puzzleSceneName;
    [SerializeField] private string doorToOpenID;

    public void Interact()
    {
        PuzzleSession.doorToOpenID = doorToOpenID;

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player != null)
        {
            player.SetMovementState(false);
        }

        SceneTransition transition =
            FindAnyObjectByType<SceneTransition>();

        if (transition != null)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            transition.LoadScene(puzzleSceneName);
        }
    }
}
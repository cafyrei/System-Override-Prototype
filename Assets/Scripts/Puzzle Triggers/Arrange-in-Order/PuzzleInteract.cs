using UnityEngine;

public class PuzzleInteract : MonoBehaviour, IInteractable
{
    [SerializeField] private string puzzleSceneName;

    public void Interact()
    {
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
            transition.LoadScene(puzzleSceneName);
        }
        else
        {
            Debug.LogError("SceneTransition not found!");
        }
    }
}
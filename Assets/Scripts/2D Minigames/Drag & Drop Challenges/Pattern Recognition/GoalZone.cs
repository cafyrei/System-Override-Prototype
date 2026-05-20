using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PuzzleStatus.IsPuzzleCleared = true;

            SceneTransition transition = FindAnyObjectByType<SceneTransition>();
            
            if (transition != null)
            {
                string currentSceneName = gameObject.scene.name; 
                transition.UnloadScene(currentSceneName);
            }
        }
    }
}
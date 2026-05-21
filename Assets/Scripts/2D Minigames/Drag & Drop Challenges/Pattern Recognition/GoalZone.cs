using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    [SerializeField] private string buildingID = "Building1";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (!PuzzleStatus.ClearedPuzzles.Contains(buildingID))
        {
            PuzzleStatus.ClearedPuzzles.Add(buildingID);
        }

        SceneTransition transition = FindAnyObjectByType<SceneTransition>();

        if (transition != null)
        {
            string currentSceneName = gameObject.scene.name;
            transition.UnloadScene(currentSceneName);
        }
    }
}
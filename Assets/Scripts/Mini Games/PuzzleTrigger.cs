using UnityEngine;
using UnityEngine.UIElements;

public class EnemyPuzzleTrigger : MonoBehaviour
{
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private QuizManager quizManager;

    public GameObject player;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (collision.CompareTag("Player"))
        {
            triggered = true;

            TriggerPuzzle(collision.gameObject);

            player.GetComponent<PlayerMovement2D>().enabled = true;
        }
    }

    private void TriggerPuzzle(GameObject player)
    {
        Debug.Log("Puzzle Triggered");

        Time.timeScale = 0.2f;

        puzzlePanel.SetActive(true);
        
        quizManager.StartPuzzle(this.gameObject);
        

        PlayerMovement2D movement =
            player.GetComponent<PlayerMovement2D>();

        if (movement != null)
        {
            movement.enabled = false;
        }
    }
}
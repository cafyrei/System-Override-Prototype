using UnityEngine;

public class EnemyPuzzleTrigger : MonoBehaviour
{
    [SerializeField] private GameObject puzzlePanelPrefab;
    [SerializeField] private QuizManager quizManager;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (collision.CompareTag("Player"))
        {
            triggered = true;

            TriggerPuzzle(collision.gameObject);
        }
    }

    private void TriggerPuzzle(GameObject player)
    {
        Debug.Log("Puzzle Triggered");

        Time.timeScale = 0.2f;

        GameObject panelInstance =
            Instantiate(puzzlePanelPrefab);

        panelInstance.transform.SetParent(
            GameObject.Find("Pattern-Recognition-Canvas").transform,
            false
        );

        panelInstance.SetActive(true);

        quizManager.StartPuzzle(gameObject, panelInstance);

        PlayerMovement2D movement =
            player.GetComponent<PlayerMovement2D>();

        if (movement != null)
            movement.enabled = false;
    }
}
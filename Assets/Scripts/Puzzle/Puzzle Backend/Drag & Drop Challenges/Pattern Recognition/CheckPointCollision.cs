using UnityEngine;
using UnityEngine.UI;

public class CheckPointCollision : MonoBehaviour
{
    [SerializeField] private Image progressCircle;
    [SerializeField] private float timeToComplete = 3f;

    private float elapsedTime;
    private bool playerInside;
    private bool completed;

    [SerializeField] private QuizManager quizManager;
    

    private void Update()
    {
        if (!playerInside || completed)
            return;

        elapsedTime += Time.deltaTime;
        progressCircle.fillAmount =
            Mathf.Clamp01(elapsedTime / timeToComplete);

        if (elapsedTime >= timeToComplete)
        {
            completed = true;
            quizManager.numberOfKey++;
            Debug.Log(quizManager.numberOfKey);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;

            // OPEN FOR FURTHER IMPROVE
        }
    }
}
using UnityEngine;

public class DroneStage : MonoBehaviour
{
    [Header("Next Stage")]
    [SerializeField] private DroneStage nextStage;
    [SerializeField] private Animator nextStageAnimator;
    [SerializeField] private RepeatingDialogue repeatingDialogue;

    private void OnEnable()
    {
        if (repeatingDialogue != null)
            repeatingDialogue.StartRepeating();
    }

    public void CorrectAnswer(DataDrone drone)
    {
        Destroy(drone.gameObject);

        gameObject.SetActive(false);

        if (nextStage != null)
        {
            nextStage.gameObject.SetActive(true);

            if (nextStageAnimator != null)
            {
                nextStageAnimator.SetTrigger("Activate");
            }
        }
        else
        {
            ObjectiveManager.Instance.AddProgress(1);
        }
    }

    public void WrongAnswer(DataDrone drone)
    {
        Debug.Log("Wrong Answer!");
    }
}
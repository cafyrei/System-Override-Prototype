using UnityEngine;

public class TriggerPointsScript : MonoBehaviour
{
   [SerializeField] GameObject player;
   [SerializeField] PlayerMovement  playerMovement;
   [SerializeField] FuturisticPistol  futuristicPistol;
   EveTutorialScript eve;
    void Start()
    {
        eve = FindAnyObjectByType<EveTutorialScript>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            playerMovement.SetMovementState(false);
            Time.timeScale = 1f;
            futuristicPistol.SetAimState(false);

            Debug.Log("Next Step");

            ObjectiveManager.Instance.NextObjective();

            eve.CompleteStep();
            gameObject.SetActive(false);
        }
    }
}

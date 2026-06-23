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
            futuristicPistol.SetAimState(false);

            ObjectiveManager.Instance.NextObjective();

            eve.CompleteStep();
            gameObject.SetActive(false);
        }
    }
}

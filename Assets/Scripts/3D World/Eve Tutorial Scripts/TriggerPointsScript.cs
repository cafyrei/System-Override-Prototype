using UnityEngine;
using System.Collections;

public class TriggerPointsScript : MonoBehaviour
{
    [SerializeField] GameObject player;
    PlayerMovement playerMovement;
    FuturisticPistol futuristicPistol;

    EveTutorialScript eve;
    private bool hasTriggered = false;

    void Start()
    {
        eve = FindAnyObjectByType<EveTutorialScript>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        futuristicPistol = FindAnyObjectByType<FuturisticPistol>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.gameObject == player)
        {
            hasTriggered = true;
            StartCoroutine(WaitForPosterThenDisable());
        }
    }

    IEnumerator WaitForPosterThenDisable()
    {
        playerMovement.SetMovementState(false);
        futuristicPistol.SetAimState(false);

        ObjectiveManager.Instance.NextObjective();

        // Reset this first so it does not use the old true value
        eve.doneShowingPoster = false;

        eve.CompleteStep();

        // Wait until Eve finishes focusing on the poster
        yield return new WaitUntil(() => eve.doneShowingPoster);

        gameObject.SetActive(false);
    }
}
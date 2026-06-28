using UnityEngine;
using System.Collections;

public class TriggerPointsScript : MonoBehaviour
{
    [SerializeField] GameObject player;

    private EveTutorialScript eve;
    private bool hasTriggered = false;

    void Start()
    {
        eve = FindAnyObjectByType<EveTutorialScript>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.gameObject == player)
        {
            hasTriggered = true;
            StartCoroutine(SkipStepThenDisable());
        }
    }

    IEnumerator SkipStepThenDisable()
    {
        eve.ForceCompleteStep();

        yield return new WaitUntil(() => eve.doneShowingPoster);

        gameObject.SetActive(false);
    }
}
using UnityEngine;

public class TriggerPointsScript : MonoBehaviour
{
   [SerializeField] GameObject player;
   EveTutorialScript eve;
    void Start()
    {
        eve = FindAnyObjectByType<EveTutorialScript>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            eve.CompleteStep();
            gameObject.SetActive(false);
        }
    }
}

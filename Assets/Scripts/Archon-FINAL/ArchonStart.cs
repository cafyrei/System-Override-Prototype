using System.Collections;
using UnityEngine;

public class ArchonStart : MonoBehaviour
{
    [SerializeField] GameObject archon;
    [SerializeField] GameObject decoyArchon;
    [SerializeField] float time;
    bool isDone = false;
    void Start()
    {
        archon.SetActive(false);
        decoyArchon.SetActive(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDone) return;
        if (other.CompareTag("Player"))
        {
            StartCoroutine(StartAttack(time));
            isDone = true;
        }
    }

    IEnumerator StartAttack(float time)
    {
        archon.SetActive(false);
        decoyArchon.SetActive(true);

        yield return new WaitForSeconds(time);
        
        archon.SetActive(true);
        decoyArchon.SetActive(false);
    }
}

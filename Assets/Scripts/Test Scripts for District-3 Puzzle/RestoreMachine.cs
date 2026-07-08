using System.Collections;
using UnityEngine;

public class RestoreMachine : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Broken"))
        {
            StartCoroutine(CollectAndReturn(other.gameObject));
        }
    }

    private IEnumerator CollectAndReturn(GameObject chip)
    {
        chip.tag = "Restored";
        chip.SetActive(false);
        chip.GetComponent<MeshRenderer>().material.color = Color.green;
        
        yield return new WaitForSeconds(1.5f);

        chip.SetActive(true);
    }
}

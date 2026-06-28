using System.Collections;
using UnityEngine;

public class BrokenMachine : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject chip;
    BoxCollider boxCollider;
    [SerializeField] GameObject finalMachine;
    Material material;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = false;
        material = finalMachine.GetComponent<MeshRenderer>().material;
    }
    public void Interact()
    {
        Debug.Log("Interacted with object: " + gameObject.name);
        Debug.Log(Random.Range(0,100));

        StartCoroutine(WaitForBlockSpawn());
    }

    IEnumerator WaitForBlockSpawn()
    {
        Instantiate(chip, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(2f);
        boxCollider.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Restored"))
        {
            // chip.SetActive(false);
            other.gameObject.SetActive(false);
            material.color = Color.green;
        }
    }
}

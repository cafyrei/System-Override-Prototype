using System.Collections;
using UnityEngine;

public class BrokenMachine : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject chip;
    [SerializeField] GameObject correspondingLight;
    [SerializeField] FinalMachine finalMachine;

    BoxCollider boxCollider;
    Material material;

    bool chipSpawned;
    bool restored;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = false;

        material = correspondingLight.GetComponent<MeshRenderer>().material;
    }

    public void Interact()
    {
        if (chipSpawned) return;

        chipSpawned = true;

        Debug.Log("Interacted with object: " + gameObject.name);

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
        if (restored) return;

        if (other.gameObject.CompareTag("Restored"))
        {
            restored = true;

            other.gameObject.SetActive(false);

            material.color = Color.green;

            finalMachine.LightTurnedGreen(correspondingLight);
        }
    }
}
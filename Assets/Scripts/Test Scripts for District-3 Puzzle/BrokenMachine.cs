using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class BrokenMachine : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject chip;
    [SerializeField] GameObject correspondingLight;
    [SerializeField] FinalMachine finalMachine;
    [SerializeField] CinemachineCamera cinemachineCamera;
    [SerializeField] GameObject brokenStatus;
    [SerializeField] GameObject restoredStatus;
    [SerializeField] GameObject interactionPrompt;

    BoxCollider boxCollider;
    Material material;

    bool chipSpawned;
    bool restored;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = false;

        material = correspondingLight.GetComponent<MeshRenderer>().material;

        brokenStatus.SetActive(true);
        interactionPrompt.SetActive(true);
        restoredStatus.SetActive(false);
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

    IEnumerator WaitForCameraSwitch()
    {
        cinemachineCamera.Priority = 50;
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        player.SetMovementState(false);

        yield return new WaitForSeconds(1f);

        material.color = Color.green;
        finalMachine.LightTurnedGreen(correspondingLight);

        yield return new WaitForSeconds(1f);

        cinemachineCamera.Priority = 0;
        player.SetMovementState(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (restored) return;

        if (other.gameObject.CompareTag("Restored"))
        {
            restored = true;

            other.gameObject.SetActive(false);
            brokenStatus.SetActive(false);
            restoredStatus.SetActive(true);
            interactionPrompt.SetActive(false);

            StartCoroutine(WaitForCameraSwitch());
        }
    }
}
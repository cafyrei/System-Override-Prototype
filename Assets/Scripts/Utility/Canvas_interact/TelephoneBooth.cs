using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class TelephoneBooth : MonoBehaviour, IInteractable, InteractInterface
{
    [SerializeField] GameObject boothImage;
    PlayerMovement player;
    PlayerInputHandler input;

    public bool hasInteractedWith => isDone;
    public bool isDone;

    void Start()
    {
        boothImage.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
        input = GetComponent<PlayerInputHandler>();

    }

    public void Interact()
    {
        if (isDone) return;
        
        player.SetMovementState(false);
        boothImage.SetActive(true);
        isDone = true;

    }

    public void OnButtonClick()
    {
        player.SetMovementState(true);
        boothImage.SetActive(false);
        
        ObjectiveManager.Instance.AddCollectProgress(1);
    }
}

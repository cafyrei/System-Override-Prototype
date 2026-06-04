using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class TelephoneBooth : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject boothImage;
    PlayerMovement player;
    PlayerInputHandler input;

    bool hasInteractedWith;

    void Start()
    {
        boothImage.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
        input = GetComponent<PlayerInputHandler>();

    }

    public void Interact()
    {
        if (hasInteractedWith) return;
        
        player.SetMovementState(false);
        boothImage.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        hasInteractedWith = true;
    }

    public void OnButtonClick()
    {
        player.SetMovementState(true);
        boothImage.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        ObjectiveManager.Instance.AddProgress(1);
        Debug.Log("CLICKED");
    }
}

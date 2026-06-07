using UnityEngine;

public class MemoryChip : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] GameObject canvas;

    [Header("Codex")]
    [SerializeField] CodexEntry codexEntry;

    PlayerMovement player;
    PlayerInputHandler input;
    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        input = FindAnyObjectByType<PlayerInputHandler>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        player.SetMovementState(false);
        canvas.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        input.DisableMenu();
    }
    
    public void OnButtonClick()
    {
        ObjectiveManager.Instance.AddProgress(1);
        player.SetMovementState(true);
        canvas.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        input.EnableMenu();
        CodexManager.Instance.UnlockEntry(codexEntry);
        
        // Add logic to add to codex
        gameObject.SetActive(false);
    }


}

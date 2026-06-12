using UnityEngine;

public class MemoryChip : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private GameObject canvas;

    [Header("Codex")]
    [SerializeField] private CodexEntry codexEntry;

    private PlayerMovement player;
    private PlayerInputHandler input;

    private bool collected = false;

    private void Start()
    {
        if (canvas != null)
        {
            canvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;
        SoundManager.PlaySound(SoundType.COLLECTIBLE_PICKUP);

        player = other.GetComponentInParent<PlayerMovement>();
        input = other.GetComponentInParent<PlayerInputHandler>();

        if (player == null || input == null) return;

        player.SetMovementState(false);
        input.DisableMenu();

        if (canvas != null)
        {
            canvas.SetActive(true);
        }


    }

    public void OnButtonClick()
    {
        if (collected) return;

        collected = true;

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.AddProgress(1);
        }

        if (CodexManager.Instance != null && codexEntry != null)
        {
            CodexManager.Instance.UnlockEntry(codexEntry);
        }

        if (player != null)
        {
            player.SetMovementState(true);
        }

        if (input != null)
        {
            input.EnableMenu();
        }

        if (canvas != null)
        {
            canvas.SetActive(false);
        }

        gameObject.SetActive(false);
    }
}
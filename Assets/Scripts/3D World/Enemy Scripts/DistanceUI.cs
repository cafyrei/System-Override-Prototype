using UnityEngine;
using UnityEngine.InputSystem;

public class DistanceUI : MonoBehaviour
{
    [SerializeField] GameObject ui;
    [SerializeField] GameObject player;

    PlayerInputHandler playerInput;
    private bool isPlayerInside;
    void Start()
    {
        ui.SetActive(false);
        playerInput = GetComponent<PlayerInputHandler>();
    }

    
    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, transform.position);

        if (distance < 5f)
        {
            ui.SetActive(true);
            // if (playerInput.InteractTap)
            // {
            //     // Open prompt
            //     Debug.Log("Open Prompt");
            // }
        }
        else
        {
            ui.SetActive(false);
        }
    }
}

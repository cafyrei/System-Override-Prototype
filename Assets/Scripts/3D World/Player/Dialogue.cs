using UnityEngine;
using TMPro;
public class Dialogue : MonoBehaviour
{
    [Header("Dialogue Lines")]
    [SerializeField] TextMeshProUGUI textComponent;
    [SerializeField] string[] lines;
    [SerializeField] private DialogueData dialogueData;

    [Header("Game UI")]
    [SerializeField] GameObject PlayerUI;
    [SerializeField] GameObject ObjectiveUI;

    [Header("Player Reference")]
    // [SerializeField] private FuturisticPistol futuristicPistol;
    PlayerInputHandler input;
    PlayerMovement playerMovement;
    int index;
    void Start()
    {
        textComponent.text = string.Empty;
        input = FindAnyObjectByType<PlayerInputHandler>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();

        // Movement State Activation
        playerMovement.SetMovementState(false);
        
        // futuristicPistol.SetAimState(false);

        // UI State Activation
        PlayerUI.SetActive(false);
        ObjectiveUI.SetActive(false);

        textComponent.text = lines[0];
    }

    // Update is called once per frame
    void Update()
    {
        if (input.AttackTap)
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                textComponent.text = lines[index];
            }
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;

            textComponent.text = string.Empty;
        }
        else
        {
            gameObject.SetActive(false);

            // Movement Related Activation
            playerMovement.SetMovementState(true);
            // futuristicPistol.SetAimState(true);

            // UI Related Activation
            PlayerUI.SetActive(true);
            ObjectiveUI.SetActive(true);

            DialogueManager.Instance.StartDialogue(dialogueData);
        }
    }
}

using UnityEngine;
using TMPro;
public class Dialogue : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textComponent;
    [SerializeField] string[] lines;

    [SerializeField] GameObject PlayerUI;
    [SerializeField] GameObject ObjectiveUI;
    PlayerInputHandler input;
    PlayerMovement playerMovement;
    int index;
    void Start()
    {
        textComponent.text = string.Empty;
        input = FindAnyObjectByType<PlayerInputHandler>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();

        playerMovement.SetMovementState(false);
        PlayerUI.SetActive(false);
        ObjectiveUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (input.Attack)
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else {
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
            playerMovement.SetMovementState(true);
            PlayerUI.SetActive(true);
            ObjectiveUI.SetActive(true);

        }
    }
}

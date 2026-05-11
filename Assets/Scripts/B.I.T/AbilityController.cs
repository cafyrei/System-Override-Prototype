using UnityEngine;

public class AbilityController : MonoBehaviour
{
    public PlayerInputHandler input;
    public PlayerMovement playerMovement;
    public BitManager bit;

    void Awake()
    {
        input = GetComponentInParent<PlayerInputHandler>();
        bit = GetComponent<BitManager>();
        playerMovement = GetComponentInParent<PlayerMovement>();

        if (bit == null)
            Debug.LogError("BitManager not found!");
        if (input == null)
            Debug.LogError("PlayerInputHandler not found!");
        if (playerMovement == null)
            Debug.LogError("PlayerMovement not found!");
    }

    void Update()
    {
        if (bit.currentModule == null)
        {
            Debug.LogError("Current module is NULL");
            return;
        }

        // Debug.Log("Abilities in module: " + bit.currentModule.activeAbilities.Count);

        foreach (var ability in bit.currentModule.activeAbilities)
        {
            if (ability == null)
            {
                Debug.LogError("NULL ability found in list!");
                continue;
            }

            ability.TryExecute(input, playerMovement);
        }
    }
}
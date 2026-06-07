using UnityEngine;

public class AttackSpeedPassive : PassiveAbility
{
    [Header("Attack Speed Boost")]
    public float attackSpeedMultiplier = 1.5f;

    private PlayerCombat playerCombat;
    private float originalAttackSpeed;

    public override void Activate()
    {
        playerCombat = GetComponentInParent<PlayerCombat>();

        if (playerCombat == null)
        {
            Debug.LogError("PlayerCombat not found!");
            return;
        }

        // store original value
        originalAttackSpeed = playerCombat.attackSpeed;

        // apply boost
        playerCombat.attackSpeed *= attackSpeedMultiplier;

    }

    public override void Deactivate()
    {
        if (playerCombat == null) return;

        // restore original value
        playerCombat.attackSpeed = originalAttackSpeed;

    }
}
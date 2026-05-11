using UnityEngine;

public abstract class ActiveAbility : Ability
{
    public ModuleType moduleType;
    public abstract void TryExecute(PlayerInputHandler input, PlayerMovement movement);
}
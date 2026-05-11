using UnityEngine;

public abstract class PassiveAbility : Ability
{
    public ModuleType moduleType;
    public virtual void Activate() { }
    public virtual void Deactivate() { }
}
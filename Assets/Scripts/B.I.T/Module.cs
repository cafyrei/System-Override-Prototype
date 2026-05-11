using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Module
{
    public ModuleType type;
    public List<ActiveAbility> activeAbilities;
    public List<PassiveAbility> passiveAbilities;

    
}
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Module
{
    public ModuleType type;

    public List<Renderer> moduleRenderers;
    public Color moduleColor;

    public List<ActiveAbility> activeAbilities;
    public List<PassiveAbility> passiveAbilities;
}
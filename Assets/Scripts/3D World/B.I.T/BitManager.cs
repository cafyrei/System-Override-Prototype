using System.Collections.Generic;
using UnityEngine;

public class BitManager : MonoBehaviour
{
    public List<Module> modules;
    public Module currentModule;
    [SerializeField] private ModuleType debugModule;
    [SerializeField] SkillSelectorUI skillSelectorUI;

    void Start()
    {
        var allActiveAbilities = GetComponentsInChildren<ActiveAbility>();
        var allPassiveAbilities = GetComponentsInChildren<PassiveAbility>();

        foreach (var module in modules)
        {
            module.activeAbilities = new List<ActiveAbility>();
            module.passiveAbilities = new List<PassiveAbility>();

            foreach (var ability in allActiveAbilities)
            {
                if (ability.moduleType == module.type)
                    module.activeAbilities.Add(ability);
            }

            foreach (var ability in allPassiveAbilities)
            {
                if (ability.moduleType == module.type)
                    module.passiveAbilities.Add(ability);
            }
        }

        if (modules.Count > 0)
        {
            SwitchModule(modules[0].type);
        }
    }

    public void SwitchModule(ModuleType type)
    {
        // Disable old passives
        if (currentModule != null)
        {
            foreach (var passive in currentModule.passiveAbilities)
                passive.Deactivate();
        }

        // Find new module
        currentModule = modules.Find(m => m.type == type);

        if (currentModule != null)
        {
            foreach (var passive in currentModule.passiveAbilities)
                passive.Activate();

            foreach (var module in modules)
            {
                foreach (var renderer in module.moduleRenderers)
                {
                    if (renderer == null) continue;

                    var mat = renderer.material;

                    if (module == currentModule)
                    {
                        // ACTIVE MODULE
                        mat.SetColor("_BaseColor", module.moduleColor);

                        mat.EnableKeyword("_EMISSION");
                        mat.SetColor("_EmissionColor", module.moduleColor * 5f);
                    }
                }
            }
        }

        skillSelectorUI.SetModule(type);
    }
}
using UnityEngine;

public class SkillSelectorUI : MonoBehaviour
{
    [SerializeField] GameObject DisruptionUI;
    [SerializeField] GameObject SupportUI;
    [SerializeField] GameObject DefenseUI;
    ModuleType currentType;
    
    public void SetModule(ModuleType type)
    {
        currentType = type;
        DisruptionUI.SetActive(type == ModuleType.Disruption);
        SupportUI.SetActive(type == ModuleType.Support);
        DefenseUI.SetActive(type == ModuleType.Defense);

        Debug.Log($"Type: {type} and Module: {ModuleType.Disruption}");
        // return;
    }
}

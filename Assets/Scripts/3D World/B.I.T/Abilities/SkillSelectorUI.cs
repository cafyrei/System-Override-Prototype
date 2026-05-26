using UnityEngine;

public class SkillSelectorUI : MonoBehaviour
{
    [Header("Modules UI")]
    [SerializeField] GameObject DisruptionUI;
    [SerializeField] GameObject SupportUI;
    [SerializeField] GameObject DefenseUI;

    [Header("Modules Sounds")]
    [SerializeField] AudioClip switchSound;
    
    public void SetModule(ModuleType type)
    {
        DisruptionUI.SetActive(type == ModuleType.Disruption);
        SupportUI.SetActive(type == ModuleType.Support);
        DefenseUI.SetActive(type == ModuleType.Defense);
        SoundManager.PlaySound(SoundType.SELECT_SKILL);
        // return;
    }
}

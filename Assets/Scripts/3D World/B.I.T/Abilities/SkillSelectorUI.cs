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
        SoundManager.instance.PlaySoundFXClip(switchSound, 0.8f);
        // return;
    }
}

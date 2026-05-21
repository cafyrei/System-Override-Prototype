using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldownUI : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Ability skill;

    void Update()
    {
        image.fillAmount = 1f - (skill.GetRemainingCooldown() / skill.cooldown);
    }
}

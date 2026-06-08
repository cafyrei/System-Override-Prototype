using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityCooldownUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI cooldownText;

    [Header("Ability Setup")]
    [SerializeField] private Ability skill;

    void Update()
    {
        if (image == null || cooldownText == null || skill == null)
        {
            return; 
        }

        float maxCooldown = skill.cooldown;
        if (maxCooldown <= 0f)
        {
            image.fillAmount = 1f;
            cooldownText.alpha = 0f;
            return;
        }

        float remaining = skill.GetRemainingCooldown();

        image.fillAmount = 1f - (remaining / maxCooldown);

        if (remaining > 0f)
        {
            cooldownText.text = Mathf.CeilToInt(remaining).ToString();
            cooldownText.alpha = 1f;
        }
        else
        {
            cooldownText.alpha = 0f;
        }
    }

    public void SetTrackedAbility(Ability newSkill)
    {
        skill = newSkill;
    }
}
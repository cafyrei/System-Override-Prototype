using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityCooldownUI : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Ability skill;
    [SerializeField] TextMeshProUGUI cooldownText;


    void Start()
    {
    }
    void Update()
    {
        image.fillAmount = 1f - (skill.GetRemainingCooldown() / skill.cooldown);

        cooldownText.text = ((int)skill.GetRemainingCooldown()).ToString();

        if (image.fillAmount == 1f)
            cooldownText.alpha = 0f;
        else
            cooldownText.alpha = 1f;
    }
}

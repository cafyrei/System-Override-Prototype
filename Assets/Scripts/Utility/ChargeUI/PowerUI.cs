using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private TextMeshProUGUI statusText;

    public int currentPower;
    public int maxPower = 100;

    public void AddPower(int amount)
    {
        currentPower += amount;
        currentPower = Mathf.Clamp(currentPower, 0, maxPower);

        slider.value = (float)currentPower / maxPower;

        valueText.text = $"power = {currentPower}";

        if (currentPower >= maxPower)
        {
            statusText.text = "CANNON ONLINE";
            ObjectiveManager.Instance.AddProgress(1);
        }
    }
}
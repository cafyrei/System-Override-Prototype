using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SildingChipManager : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI resultText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (slider.value == 1)
        {
            resultText.text = "SUCCESS";
            slider.interactable = false;
        }
        else
        {
            resultText.text = "SWIPE TO COMPLETE";
        }
    }
}

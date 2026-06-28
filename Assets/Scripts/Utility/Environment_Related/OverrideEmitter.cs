using TMPro;
using UnityEngine;

public class OverrideEmitter : MonoBehaviour
{
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField input1;
    [SerializeField] private TMP_InputField input2;

    [Header("Correct Answers")]
    [SerializeField] private string answer1;
    [SerializeField] private string answer2;

    [Header("Signal")]
    [SerializeField] private SignalEmitter signalEmitter;

    [Header("Jammer Reference")]
    [SerializeField] private JammerController jammerController;

    public bool overrideSuccess = false;

    public void SubmitAnswers()
    {
        bool correct1 = input1.text.Trim().ToLower() == answer1.ToLower();
        bool correct2 = input2.text.Trim().ToLower() == answer2.ToLower();

        // Reset colors
        input1.textComponent.color = Color.white;
        input2.textComponent.color = Color.white;

        if (!correct1)
            input1.textComponent.color = Color.red;

        if (!correct2)
            input2.textComponent.color = Color.red;

        if (correct1 && correct2)
        {
            overrideSuccess = true;
            signalEmitter.EnableSignal();

            jammerController.CloseOverridePanel();
        }
    }
}
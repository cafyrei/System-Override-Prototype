using UnityEngine;
using TMPro;

public class PuzzleValidator : MonoBehaviour
{
    [Header("Puzzle Inputs")]
    public TMP_InputField[] inputFields;

    [Header("Correct Answers")]
    public string[] correctAnswers;

    // [Header("UI")]
    // public TMP_Text resultText;

    public void CheckAnswers()
    {
        // bool allCorrect = true;

        // Check if amount matches
        if(inputFields.Length != correctAnswers.Length)
        {
            Debug.LogError("Input Fields and Correct Answers count do not match!");
            return;
        }

        // Loop through every blank
        for(int i = 0; i < inputFields.Length; i++)
        {
            string playerAnswer = inputFields[i].text.Trim();

            if(playerAnswer != correctAnswers[i])
            {
                // allCorrect = false;
                break;
            }
        }

        // Final result
        // if(allCorrect)
        // {
        //     resultText.text = "SYSTEM OVERRIDE COMPLETE";
        // }
        // else
        // {
        //     resultText.text = "ERROR DETECTED";
        // }
    }
}
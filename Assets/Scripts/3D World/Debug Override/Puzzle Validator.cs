using UnityEngine;
using TMPro;
using System;

public class PuzzleValidator : MonoBehaviour
{
    [Header("Assign All Input Boxes Here")]
    [SerializeField] private ItemDataDebugOverride[] activeInputs;
    [SerializeField] private EnemyAI enemyAI;

    // Call this via your UI "Submit" Button OnClick event
    public void CheckAllAnswers()
    {
        if (activeInputs == null || activeInputs.Length == 0)
        {
            Debug.LogError("❌ Submit failed: No inputs are assigned in the PuzzleValidator inspector array!");
            return;
        }

        bool isEverythingCorrect = true;

        foreach (ItemDataDebugOverride item in activeInputs)
        {
            // If the cache missed, manually look for the input field right now
            if (item.inputField == null)
            {
                item.inputField = item.GetComponent<TMP_InputField>();
            }

            if (item.inputField == null)
            {
                Debug.LogError($"Item field missing on {item.gameObject.name}!");
                continue;
            }

            string playerInput = item.inputField.text.Trim();
            string correctText = item.correctAnswer.Trim();

            if (string.Equals(playerInput, correctText, System.StringComparison.OrdinalIgnoreCase))
            {
                item.inputField.textComponent.color = Color.green; 
            }
            else
            {
                isEverythingCorrect = false;
                item.inputField.textComponent.color = Color.red;
            }
        }

        if (isEverythingCorrect)
        {
            enemyAI.OverrideForDuration(55f);
            Debug.Log("Enemy Override");
        }
        else
        {
            Debug.Log("Mistakes found in puzzle answers.");
        }
    }
}
using UnityEngine;
using TMPro;

public class ItemDataDebugOverride : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public int id;
    public string correctAnswer;

    [HideInInspector] public TMP_InputField inputField;

    void Awake()
    {
        inputField = GetComponent<TMP_InputField>();
        if (inputField == null)
        {
            inputField = GetComponentInChildren<TMP_InputField>();
        }
    }
}
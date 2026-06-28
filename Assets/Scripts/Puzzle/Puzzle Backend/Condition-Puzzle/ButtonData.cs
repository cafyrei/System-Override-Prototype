using UnityEngine;
using UnityEngine.UI;

public class ButtonData : MonoBehaviour
{
    [SerializeField] bool isCorrectAnswer;
    ConditionManager conditionManager;
    
    void Start()
    {
        conditionManager = FindAnyObjectByType<ConditionManager>();
    }
    public void OnButtonClick ()
    {
        conditionManager.ChangeQuestion(isCorrectAnswer);
    }
}

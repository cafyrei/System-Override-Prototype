using UnityEngine;
using TMPro;
using System;
public class Timer : MonoBehaviour
{
    
    float time = 20f;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TimeManipulator timeManipulator;
    [SerializeField] GameObject puzzleCanvas;
    [SerializeField] MouseState mouse;
    bool TimesUp = false;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (TimesUp) return;
        time -= Time.unscaledDeltaTime;
        timerText.text = MathF.Ceiling(time).ToString();

        if (time <= 0)
        {
            TimesUp = true;
            ClosePrompt();
        }
    }

    public void ClosePrompt()
    {
        timeManipulator.ResumeTime();
        puzzleCanvas.SetActive(false);
        mouse.LockMouse();
    }
}

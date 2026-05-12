using UnityEngine;

public class TimeManipulator : MonoBehaviour
{
    
    public void PauseTime()
    {
        Time.timeScale = 0f;
    }

    public void ResumeTime()
    {
        Time.timeScale = 1f;
    }
}


using System;
using UnityEngine;

[Serializable]
public class DebugProblem : MonoBehaviour
{
    [TextArea(5,10)]
    public string brokenCode;
    public string correctAnswer;
}

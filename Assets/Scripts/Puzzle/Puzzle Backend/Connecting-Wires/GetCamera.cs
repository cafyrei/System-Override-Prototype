using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class PuzzleCanvasSetup : MonoBehaviour
{
    private void OnEnable()
    {
        Canvas canvas = GetComponent<Canvas>();

        Camera mainCam = Camera.main;

        if (mainCam == null)
        {
            Debug.LogError("No MainCamera found. Make sure your main camera is tagged MainCamera.");
            return;
        }

        canvas.worldCamera = mainCam;
    }
}
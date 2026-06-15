using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager Instance { get; private set; }

    [SerializeField] private GameObject[] canvasUI;

    private void Awake()
    {
        Instance = this;
    }

    public void SetCanvasState(bool state)
    {
        foreach (var ui in canvasUI)
        {
            if (ui != null)
                ui.SetActive(state);
        }
    }
}
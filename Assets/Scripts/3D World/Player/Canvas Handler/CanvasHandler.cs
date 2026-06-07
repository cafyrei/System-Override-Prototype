using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasHandler : MonoBehaviour
{
    Canvas[] canvas;
    void Start()
    {
        canvas = FindObjectsByType<Canvas>();
    }

    void OnDisable()
    {
        foreach (Canvas c in canvas)
        {
            c.gameObject.SetActive(false);
        }
    }

    void OnEnable()
    {
        foreach (Canvas c in canvas)
        {
            c.gameObject.SetActive(false);
        }
    }
}

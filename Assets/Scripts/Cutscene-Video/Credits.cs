using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
    public float distance = 10f;   // Total distance to move upward
    public float duration = 5f;   // Time in seconds
    [SerializeField] GameObject gameCompleted;

    void Start()
    {
        StartCoroutine(MoveUpCoroutine());
        gameCompleted.SetActive(false);
    }

    IEnumerator MoveUpCoroutine()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * distance;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            yield return null;
        }

        transform.position = endPos;
        gameCompleted.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void MainMenu()
    {
        try
        {
            LoadingScreen.Instance.SwitchToScene("Main-Menu-Rework");
        }
        catch
        {
            SceneManager.LoadScene("Main-Menu-Rework");
        }
        // SceneManager.LoadScene("Main_Menu");
    }
}
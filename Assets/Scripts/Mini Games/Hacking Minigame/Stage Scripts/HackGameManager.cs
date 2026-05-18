using UnityEngine;
using TMPro;

public class HackGameManager : MonoBehaviour
{
    public static HackGameManager Instance;

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;

    [SerializeField] private TextMeshProUGUI timerText;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;

    [SerializeField] private GameObject losePanel;

    private bool gameEnded;

    private int totalCores;
    private int destroyedCores;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterCore()
    {
        totalCores++;
    }

    public void OnCoreDestroyed()
    {
        destroyedCores++;

        if (destroyedCores >= totalCores)
        {
            Win();
        }
    }


    private void Update()
    {
        Debug.Log("Registered Cores: " + totalCores + " Destroyed Cores: " + destroyedCores);  

        if (gameEnded)
            return;

        timeLimit -= Time.deltaTime;

        timerText.text =
            Mathf.Ceil(timeLimit).ToString();

        if (timeLimit <= 0)
        {
            Lose();
        }
    }

    public void Win()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Lose()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        losePanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
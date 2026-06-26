using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounterManager : MonoBehaviour
{
    public int remainingDummies = 7;
    public int remainingIgor = 2;
    public GameObject igorPrefab;
    bool isDone = false;
    public static bool igorSpawned;

    [SerializeField] GameObject completePanel;
    [SerializeField] PlayerMovement player;
    [SerializeField] CinemachineCamera cinemachineCamera;

    void Start()
    {
        EnemyAI.isActive = false;
        igorPrefab.SetActive(false);
    }

    // FOR PLAYTEST ONLY, CHANGE THIS CURRENT METHOD DUE TO MEMORY INEFFICIENCIES
    void Update()
    {
        if (igorPrefab.IsDestroyed())
        {
            OnIgorDestroyed();
        }
    }

    public void OnDummyDestroyed()
    {
        remainingDummies--;

        Debug.Log("Remaining Dummies: " + remainingDummies);

        if (remainingDummies <= 0)
        {
            EnemyAI.isActive = true;
            igorPrefab.SetActive(true);
            igorSpawned = true;
        }
    }

    public void OnIgorDestroyed()
    {
        remainingIgor--;

        Debug.Log("Remaining Igor: " + remainingIgor);

        if (remainingIgor <= 0)
        {
            if (isDone) return;
            Debug.Log("youre in here bitchass");
            player.SetMovementState(false, 0f);
            cinemachineCamera.Priority = 20;
            CanvasManager.Instance.SetCanvasState(false);

            ObjectiveManager.Instance.AddEnemyProgress(1);

            ObjectiveManager.Instance.CurrentIndex = 0;

            isDone = true;
            // SceneManager.LoadScene("District-1");
            PlayerPrefs.SetInt("districtNumber", 1);
            PlayerPrefs.Save();

            completePanel.SetActive(true);
            // LoadingScreen.Instance.SwitchToScene($"District-{PlayerPrefs.GetInt("districtNumber")}");
        }
    }
}
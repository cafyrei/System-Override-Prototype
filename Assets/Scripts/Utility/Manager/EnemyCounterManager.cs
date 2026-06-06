using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyCounterManager : MonoBehaviour
{
    public int remainingDummies = 7;
    public int remainingIgor = 2;
    public GameObject igorPrefab;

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
        }
    }

    public void OnIgorDestroyed()
    {
        remainingIgor--;

        Debug.Log("Remaining Igor: " + remainingIgor);

        if (remainingIgor <= 0)
        {
            Debug.Log("All enemies defeated! Objective complete.");
            ObjectiveManager.Instance.AddProgress(1);

            SceneManager.LoadScene("District-1");
            PlayerPrefs.SetInt("districtNumber", 1);
            PlayerPrefs.Save();
        }
    }
}
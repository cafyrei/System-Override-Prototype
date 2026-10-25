using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LeaderboardsManager : MonoBehaviour
{
    [Header("Player Score")]
    [SerializeField] public PlayerScoreManager playerScript;

    [Header("Leaderboard UI")]
    [SerializeField] private GameObject leaderboardParent;
    [SerializeField] private Transform leaderboardContentParent;
    [SerializeField] private Transform leaderboardItemPrefab;
    [SerializeField] int rank = 1;

    private bool isRefreshing;
    private bool isInitialized;

    private string leaderboardID = "Top_Programmers";

    private async void Start()
    {
        leaderboardParent.SetActive(false);

        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            isInitialized = true;
            Debug.Log("Leaderboard services initialized.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"UGS initialization failed: {e}");
        }
    }

    // Call this when the player completes a mission.
    public async Task SubmitPlayerScore()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Leaderboard services are not initialized.");
            return;
        }

        if (playerScript == null)
        {
            Debug.LogError("PlayerScoreManager is not assigned.");
            return;
        }

        try
        {
            if (playerScript.stopTimer)
            {
                int finalScore = playerScript.playerScore;

                await LeaderboardsService.Instance.AddPlayerScoreAsync(
                leaderboardID,
                finalScore
                );
            
                await UpdateLeaderboard();

                Debug.Log($"Score uploaded successfully: {finalScore}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Score submission failed: {e}");
        }
    }

    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Escape))
    //     {
    //         if (leaderboardParent.activeSelf)
    //         {
    //             leaderboardParent.SetActive(false);
    //         }
    //         else
    //         {
    //             leaderboardParent.SetActive(true);
    //             _ = UpdateLeaderboard();
    //         }
    //     }
    // }

    private async Task UpdateLeaderboard()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Leaderboard services are not initialized yet.");
            return;
        }

        if (isRefreshing)
            return;

        isRefreshing = true;

        try
        {
            LeaderboardScoresPage page =
                await LeaderboardsService.Instance.GetScoresAsync(leaderboardID);

            foreach (Transform child in leaderboardContentParent)
            {
                Destroy(child.gameObject);
            }

            foreach (LeaderboardEntry entry in page.Results)
            {
                Transform item = Instantiate(
                    leaderboardItemPrefab,
                    leaderboardContentParent
                );

                if (entry.PlayerId == AuthenticationService.Instance.PlayerId)
                {
                    HighlightPlayerEntry(item);
                }

                item.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text =
                    string.IsNullOrEmpty(entry.PlayerName)
                        ? "Anonymous Programmer"
                        : entry.PlayerName;

                item.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text =
                    entry.Score.ToString();

                item.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text =
                    $"#{rank++}";
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Leaderboard retrieval failed: {e}");
        }
        finally
        {
            isRefreshing = false;
        }
    }

    void HighlightPlayerEntry(Transform item)
    {
        // Change the background color of the player's entry to highlight it
        item.GetChild(0).GetComponent<Image>().color = Color.green;
    }
}
using System.Collections;
using UnityEditor;
using UnityEngine;

public class DistrictOverview : MonoBehaviour
{
    public float timer;
    PlayerInputHandler playerInputHandler;
    PlayerMovement playerMovement;
    private bool isWindowActive = false;
    [SerializeField] GameObject districtOverviewWindow;
    [SerializeField] GameObject districtDialogueWindow;
    void Start()
    {
        playerInputHandler = GetComponentInParent<PlayerInputHandler>();
        playerMovement = GetComponentInParent<PlayerMovement>();
        StartCoroutine(DisplayWindow());
    }


    IEnumerator DisplayWindow()
    {
        districtOverviewWindow.SetActive(false);

        yield return new WaitForSeconds(timer);

        CanvasManager.Instance.SetCanvasState(false);
        districtOverviewWindow.SetActive(true);
        isWindowActive = true;
        playerMovement.SetMovementState(false);

        yield return new WaitForSeconds(0.05f);

        CanvasManager.Instance.SetCanvasState(false);
    }

    void Update()
    {
        if (isWindowActive)
        {
            if (playerInputHandler.Jump)
            {
                CanvasManager.Instance.SetCanvasState(true);
                districtDialogueWindow.SetActive(false);
                playerMovement.SetMovementState(true);
                gameObject.SetActive(false);
                isWindowActive = false;
            }
        }
    }
}

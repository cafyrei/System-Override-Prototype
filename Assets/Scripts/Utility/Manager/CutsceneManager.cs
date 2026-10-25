using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;
    [SerializeField] PlayerInputHandler inputHandler;
    [SerializeField] private float delayBeforeShowingPanel = 2.0f;
    private void Awake()
    {
        Instance = this;
    }

    public void PlayCutscene(ObjectiveData data)
    {
        if (data == null) return;
        if (!data.hasCutscene) return;

        StartCoroutine(PlayRoutine(data));
    }

    private IEnumerator PlayRoutine(ObjectiveData data)
{

    if (CanvasManager.Instance != null)
        CanvasManager.Instance.SetCanvasState(false);

    if (inputHandler != null)
    {
        inputHandler.DisableGameplayInput();
    }
    else
    {
        Debug.LogWarning(
            "[Cutscene] InputHandler reference is missing."
        );
    }

    Debug.Log("[Cutscene] Canvas turned off. Waiting 1 second.");

    yield return new WaitForSecondsRealtime(1f);

    ObjectiveManager.Instance.IsTransitioning = true;

    if (data.cutsceneCamera != null)
        data.cutsceneCamera.Priority = 20;

    if (data.cutsceneAnimator != null)
        data.cutsceneAnimator.SetTrigger("PlayCutscene");

    Debug.Log("[Cutscene] Camera and animation triggered.");

    yield return new WaitForSecondsRealtime(
        data.delayBeforeShowingPanel
    );

    if (data.cutscenePanel != null)
    {
        data.cutscenePanel.SetActive(true);
        SoundManager.PlaySound(SoundType.TEXT_SHOW_SFX);
    }

    Debug.Log("[Cutscene] Panel displayed.");

    yield return new WaitForSecondsRealtime(
        data.cutsceneDuration
    );

    if (data.cutsceneCamera != null)
        data.cutsceneCamera.Priority = 0;

    if (data.cutscenePanel != null)
        data.cutscenePanel.SetActive(false);

    if (data.hasObjectivePanel && data.objectivePanel != null)
        data.objectivePanel.SetActive(true);

    ObjectiveManager.Instance.IsTransitioning = false;

    if (CanvasManager.Instance != null)
        CanvasManager.Instance.SetCanvasState(true);

    if (inputHandler != null)
        inputHandler.EnableGameplayInput();

    Debug.Log("[Cutscene] Routine completed.");
}
}
using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;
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
        CanvasManager.Instance.SetCanvasState(false);

        Debug.Log("CANVAS TURNED OFF");
        yield return new WaitForSeconds(1f);

        ObjectiveManager.Instance.IsTransitioning = true;

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 20;

        if (data.cutsceneAnimator != null)
            data.cutsceneAnimator.SetTrigger("PlayCutscene");

        yield return new WaitForSeconds(data.delayBeforeShowingPanel);

        if (data.cutscenePanel != null)
        {
            data.cutscenePanel.SetActive(true);
            SoundManager.PlaySound(SoundType.TEXT_SHOW_SFX);
        }

        yield return new WaitForSeconds(data.cutsceneDuration);

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 0;

        if (data.cutscenePanel != null)
            data.cutscenePanel.SetActive(false);

        if (data.hasObjectivePanel && data.objectivePanel != null)
        {
            data.objectivePanel.SetActive(true);
            Debug.Log("furu juuden");
        }

        ObjectiveManager.Instance.IsTransitioning = false;
        CanvasManager.Instance.SetCanvasState(true);
    }
}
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

        Debug.Log($"Setting {data.cutsceneCamera.name} priority to 0");
    }

    private IEnumerator PlayRoutine(ObjectiveData data)
    {
        CanvasManager.Instance.SetCanvasState(false);
        yield return new WaitForSeconds(1f);

        ObjectiveManager.Instance.IsTransitioning = true;

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 20;

        if (data.cutsceneAnimator != null)
        {
            data.cutsceneAnimator.SetTrigger("PlayCutscene");
        }

        yield return new WaitForSeconds(delayBeforeShowingPanel);

        if (data.cutscenePanel != null)
        {
            data.cutscenePanel.SetActive(true);
            SoundManager.PlaySound(SoundType.TEXT_SHOW_SFX);
        }

        yield return new WaitForSeconds(5f);

        if (data.cutsceneCamera != null)
        {
            data.cutsceneCamera.Priority = 0;
        }

        if (data.cutscenePanel != null)
        {
            data.cutscenePanel.SetActive(false);
        }

        ObjectiveManager.Instance.IsTransitioning = false;
        CanvasManager.Instance.SetCanvasState(true);
    }
}
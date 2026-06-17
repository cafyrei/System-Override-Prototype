using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;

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
        ObjectiveManager.Instance.IsTransitioning = true;

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 20;

        if (data.cutsceneAnimator != null)
        {
            data.cutsceneAnimator.Play(0); 
        }

        yield return new WaitForSeconds(2f);

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 0;

        ObjectiveManager.Instance.IsTransitioning = false;
    }
}
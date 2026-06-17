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

        Debug.Log($"Setting {data.cutsceneCamera.name} priority to 0");
    }

    private IEnumerator PlayRoutine(ObjectiveData data)
    {
        yield return new WaitForSeconds(1.3f);

        ObjectiveManager.Instance.IsTransitioning = true;

        if (data.cutsceneCamera != null)
            data.cutsceneCamera.Priority = 20;

        if (data.cutsceneAnimator != null)
        {
            data.cutsceneAnimator.SetTrigger("PlayCutscene");

        }

        yield return new WaitForSeconds(9f);

        if (data.cutsceneCamera != null)
        {
            data.cutsceneCamera.Priority = 0;
        }


        ObjectiveManager.Instance.IsTransitioning = false;
    }
}
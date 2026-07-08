using System.Collections;
using UnityEngine;

public class EndingCutscene : MonoBehaviour
{
    [SerializeField] GameObject[] panels;
    [SerializeField] GameObject completedDistrictPanel;

    void Start()
    {
        HideAllPanels();

        if (completedDistrictPanel != null)
        {
            completedDistrictPanel.SetActive(false);
        }
    }
    
    public void StartCutscene()
    {
        Debug.Log("cALLED");
        StartCoroutine(PlayPanels());
    }

    IEnumerator PlayPanels()
    {
        for (int i = 0; i < panels.Length; i++)
        {
            HideAllPanels();

            if (panels[i] != null)
            {
                panels[i].SetActive(true);
            }

            if (i == panels.Length - 1 && completedDistrictPanel != null)
            {
                completedDistrictPanel.SetActive(true);
                Time.timeScale = 0f;
            }

            yield return new WaitForSeconds(3f);
        }
    }

    void HideAllPanels()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }
}
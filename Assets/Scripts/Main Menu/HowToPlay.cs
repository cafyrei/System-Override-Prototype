using UnityEngine;
using System;

public class HowToPlay : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private GameObject[] images;

    private int index;

    public Action OnTutorialFinished;

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowPage(0);
    }

    private void ShowPage(int page)
    {
        index = page;

        for (int i = 0; i < images.Length; i++)
        {
            images[i].SetActive(i == index);
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void NextPage()
    {
        index++;

        if (index >= images.Length)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            gameObject.SetActive(false);
            OnTutorialFinished?.Invoke();
            return;
        }

        ShowPage(index);
    }
    public void PreviousPage()
    {
        if (index <= 0)
            return;

        ShowPage(index - 1);
    }
}
using UnityEngine;

public class HowToPlayMainMenu : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private GameObject[] images;

    private int index;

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
            ShowPage(0);
        }
        
        ShowPage(index);
    }

}

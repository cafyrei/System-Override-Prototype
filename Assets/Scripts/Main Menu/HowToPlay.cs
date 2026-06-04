using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class HowToPlay : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] GameObject[] images;
    int index;

    void Start()
    {
        images[index].gameObject.SetActive(true);
    }

    public void NextPage()
    {
        if (index == images.Length) index = 0;

        for (int i = 0; i < images.Length; i++)
        {
            images[i].SetActive(i == index);
        }

        index++;
    }
}

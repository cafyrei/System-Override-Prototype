using UnityEngine;

public class QuitButton : MonoBehaviour
{
    PlayerInputHandler input;

    [SerializeField] GameObject pauseMenu;
    void Start()
    {
        input = FindAnyObjectByType<PlayerInputHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (input.EnterTap)
            Application.Quit();

        if (input.PauseTap)
        {
            gameObject.SetActive(false);
        }
    }

    void OnDisable ()
    {
        pauseMenu.SetActive(true);
    }
}

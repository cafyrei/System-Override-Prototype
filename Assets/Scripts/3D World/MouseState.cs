using UnityEngine;

public class MouseState : MonoBehaviour
{

    void Start()
    {
        Cursor.visible = true;
    }
    public void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void FreeMouse()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}

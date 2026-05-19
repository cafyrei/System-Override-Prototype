using UnityEngine;
using UnityEngine.InputSystem;

public class Player2DInput : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputAction;
    public bool LeftClick { get; private set; }
    private InputAction leftClickAction;

    private void Awake()
    {

        var map = inputAction.FindActionMap("Player");

        leftClickAction = map.FindAction("Mouse_Click");

        leftClickAction.performed += _ => LeftClick = true;
    }

    private void LateUpdate()
    {
        LeftClick = false;
    }


    void OnEnable()
    {
        leftClickAction.Enable();
    }

    void OnDisable()
    {
        leftClickAction.Disable();
    }
}

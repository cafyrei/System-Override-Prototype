using UnityEngine;

public class PlayerCamera : MonoBehaviour
{

    public float Sensitivity
    {
        get => sensitivity;
        set => sensitivity = value;
    }
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform cameraPivot;
    [SerializeField, Range(0.1f, 10f)] private float sensitivity = 1f;
    [SerializeField, Range(-90f, 90f)] private float maxLookAngle = 80f;

    private PlayerInputHandler input;
    private float xRotation;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (!input) return;

        Vector2 look = input.Look * sensitivity * Time.deltaTime * 100f;
        xRotation -= look.y;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal rotation (unlimited)
        playerBody.Rotate(Vector3.up * look.x);
    }

    private void OnDestroy()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
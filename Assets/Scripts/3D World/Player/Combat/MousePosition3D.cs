using UnityEngine;
using UnityEngine.InputSystem;
public class MousePosition3D : MonoBehaviour
{
    [SerializeField] Camera camera;
    // [SerializeField] PlayerInputHandler input;
    // [SerializeField] Transform cube;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = camera.ScreenPointToRay(screenCenter);
        if (Physics.Raycast(ray, out RaycastHit raycastHit))
        {
            transform.position = raycastHit.point;
        }

        Debug.Log(transform.position);
        // cube.position = transform.position;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
public class MousePosition3D : MonoBehaviour
{
    [SerializeField] new Camera camera;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = camera.ScreenPointToRay(screenCenter);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            transform.position = hit.point;
        }
        else
        {
            transform.position = ray.GetPoint(100f);
        }
    }
}

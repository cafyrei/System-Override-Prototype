using UnityEngine;

public class LookAtPlayerUI : MonoBehaviour
{
    
    [SerializeField] Transform Cam;

    void Start()
    {
        Cam = Camera.main.transform;
    }

   
    void LateUpdate()
    {
        if (Cam == null) return;
        
        transform.LookAt(transform.position + Cam.rotation * Vector3.forward, Cam.rotation * Vector3.up);
    }
}

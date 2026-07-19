using UnityEngine;

public class Prompt : MonoBehaviour
{
    [SerializeField] Transform player;
    Vector3 vector3 = new Vector3(0, 180, 0);
    void Update()
    {
        transform.rotation = Quaternion.Euler(vector3);
        
        transform.LookAt(player);
    }
}

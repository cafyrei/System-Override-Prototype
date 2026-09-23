using UnityEngine;

public class Prompt : MonoBehaviour
{
    [SerializeField] Transform player;
    Vector3 vector3 = new Vector3(0, 0, 0);
    void Update()
    {
        transform.LookAt(player);
    }
}

using UnityEngine;

public class Prompt : MonoBehaviour
{
    [SerializeField] Transform player;
    void Update()
    {
        transform.LookAt(player);
    }
}

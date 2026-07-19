using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] private DirectionalDoor gateDoor;
    bool isDone = false;

    void OnTriggerEnter(Collider other)
    {
        if (isDone) return;
        if (other.CompareTag("Player"))
        {
            gateDoor.Open();
            isDone = true;
        }
    }
}

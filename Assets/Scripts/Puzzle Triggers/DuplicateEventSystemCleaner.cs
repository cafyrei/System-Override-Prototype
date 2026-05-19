using UnityEngine;
using UnityEngine.EventSystems;

public class DuplicateEventSystemCleaner : MonoBehaviour
{
    private void Awake()
    {
        MasterEventSystem master =
            FindAnyObjectByType<MasterEventSystem>();

        if (master != null && gameObject.GetComponent<MasterEventSystem>() == null)
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("[EventSystem] Active EventSystem is valid.");
    }
}
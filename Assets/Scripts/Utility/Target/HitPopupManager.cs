using UnityEngine;

public class HitPopupManager : MonoBehaviour
{
    public static HitPopupManager Instance;

    [SerializeField] private GameObject popupPrefab;

    void Awake()
    {
        Instance = this;
    }

    public void ShowPopup(Vector3 position, string message)
    {
        if (popupPrefab == null)
        {
            Debug.LogError("Popup Prefab is NOT assigned!");
            return;
        }

        GameObject popup = Instantiate(popupPrefab, position, Quaternion.identity);

        HitPopup hp = popup.GetComponent<HitPopup>();

        if (hp == null)
        {
            Debug.LogError("HitPopup script missing on prefab!");
            return;
        }

        hp.SetText(message);

        if (Camera.main != null)
        {
            popup.transform.LookAt(Camera.main.transform);
            popup.transform.rotation =
                Quaternion.LookRotation(Camera.main.transform.forward);
        }
    }
}
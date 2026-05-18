using UnityEngine;

public class CoreScript : MonoBehaviour
{
    void DestroyCore()
    {
        HackGameManager.Instance.Win();

        Destroy(gameObject);
    }
}

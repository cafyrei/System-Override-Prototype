using UnityEngine;

public class CoreScript : MonoBehaviour
{
    void Start()
    {
        HackGameManager.Instance.RegisterCore();
    }

    public void DestroyCore()
    {
        HackGameManager.Instance.OnCoreDestroyed();

        Destroy(gameObject);
    }
}

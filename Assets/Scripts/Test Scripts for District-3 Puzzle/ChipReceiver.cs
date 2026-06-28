using UnityEngine;

public class ChipReceiver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Restored"))
        {
            Debug.Log("received");
            Destroy(other.gameObject);
            other.gameObject.SetActive(false);
        }
    }
}

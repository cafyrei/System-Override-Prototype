using UnityEngine;
using System.Collections;

public class BlockChecker : MonoBehaviour
{

    public bool correctBlock = false;
    public bool hasBeenChecked = false;
    
    [Header("Images")] 
    [SerializeField] private GameObject puzzleImage;
    [SerializeField] private GameObject doneImage;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pressure_Block"))
        {
            // Set layer to default (0) to prevent from player carrying it again
            other.gameObject.layer = 0;

            puzzleImage.SetActive(false);
            StartCoroutine(ChangeImage());
        }
    }

    void Update()
    {
        if (correctBlock && !hasBeenChecked)
        {
            ObjectiveManager.Instance.NextObjective();
            hasBeenChecked = true;
        }
    }

    IEnumerator ChangeImage()
    {
        doneImage.SetActive(true);
        yield return new WaitForSecondsRealtime(1.5f);
        doneImage.SetActive(false);
    }
}

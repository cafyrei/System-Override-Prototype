using UnityEngine;

public class RepositoryData : MonoBehaviour
{
    public string requiredData;
    public bool isCorrectData;

    [SerializeField] GameObject defaultDisplayImage;
    [SerializeField] GameObject errorImage;

    [SerializeField] FunctionQuizManager quizManager;
    void Start()
    {
        defaultDisplayImage.SetActive(true);
        errorImage.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<BlockData>() == null) return;

        BlockData blockData = other.gameObject.GetComponent<BlockData>();

        if (requiredData == blockData.dataType)
        {
            isCorrectData = true;
            quizManager.CheckCombination();
        }
        else
        {
            errorImage.SetActive(true);
        }
    }

    void OnTriggerExit (Collider other)
    {
        isCorrectData = false;
    }
}

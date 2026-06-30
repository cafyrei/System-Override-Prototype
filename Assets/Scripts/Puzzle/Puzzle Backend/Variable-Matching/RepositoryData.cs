using UnityEngine;

public class RepositoryData : MonoBehaviour
{
    public string requiredData;
    public bool isCorrectData;

    [SerializeField] private GameObject defaultDisplayImage;
    [SerializeField] private GameObject errorImage;
    [SerializeField] private GameObject correctImage;

    [SerializeField] private FunctionQuizManager quizManager;

    private void Start()
    {
        defaultDisplayImage.SetActive(true);
        errorImage.SetActive(false);
        correctImage.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        BlockData blockData = other.GetComponent<BlockData>();

        if (blockData == null) return;

        if (requiredData == blockData.dataType)
        {
            isCorrectData = true;

            defaultDisplayImage.SetActive(false);
            errorImage.SetActive(false);
            correctImage.SetActive(true);

            quizManager.CheckCombination();
        }
        else
        {
            isCorrectData = false;

            defaultDisplayImage.SetActive(false);
            correctImage.SetActive(false);
            errorImage.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        BlockData blockData = other.GetComponent<BlockData>();

        if (blockData == null) return;

        isCorrectData = false;

        defaultDisplayImage.SetActive(true);
        errorImage.SetActive(false);
        correctImage.SetActive(false);
    }
}
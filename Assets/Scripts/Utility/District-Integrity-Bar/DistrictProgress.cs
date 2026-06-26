using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DistrictProgress : MonoBehaviour
{
    ObjectiveManager objectiveManager;
    private int totalObjectives;
    private int completedObjectives = -1;
    private float lerpSpeed = 5f;
    Slider slider;

    [Header("Visual Text")]
    [SerializeField] TextMeshProUGUI progressText;
    void Start()
    {
        objectiveManager = FindAnyObjectByType<ObjectiveManager>();
        slider = GetComponent<Slider>();

        if (objectiveManager != null)
        {
            totalObjectives = objectiveManager.objectives.Length - 1;
        }
        
        slider.minValue = 0;
        slider.maxValue = totalObjectives;
        slider.value = 0;
    }

    void Update()
    {
        int percent = Mathf.RoundToInt((slider.value / slider.maxValue) * 100f);
        progressText.text = $"{percent}% Complete";
    }

    public void AddIntegrityProgress()
    {
        completedObjectives++;

        completedObjectives = Mathf.Clamp(completedObjectives, 0, totalObjectives);
        // Issue with whole numbers since it would jump only
        // slider.value = Mathf.Lerp(slider.value, completedObjectives, lerpSpeed * Time.deltaTime);

        // slider.value = completedObjectives;
    }
}

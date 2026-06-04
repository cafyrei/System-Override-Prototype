using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class FlowchartOption
{
    public FlowNodeType nodeType;
    public Sprite sprite;
}

public class ImageSwitcher : MonoBehaviour
{
    [Header("Image Switcher Settings")]
    public Image targetImage;
    public FlowchartOption[] options;
    
    int currentIndex = 0;

    void Start()
    {
        if (options.Length > 0)
            targetImage.sprite = options[0].sprite; 
    }
    public void ChangeImage()
    {
        if(options.Length == 0) return;

        currentIndex++;

        if (currentIndex >= options.Length)
            currentIndex = 0;

        targetImage.sprite = options[currentIndex].sprite;
    }

    public FlowNodeType GetCurrentNodeType()
    {
        return options[currentIndex].nodeType;
    }


}

using UnityEngine;
using TMPro;

public class FadeText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float fadeSpeed = 2f;

    private float alpha = 0f;
    private bool fadingIn = true;

    void Update()
    {
        if (fadingIn)
        {
            alpha += Time.deltaTime * fadeSpeed;
            if (alpha >= 1f)
            {
                alpha = 1f;
                fadingIn = false;
            }
        }
        else
        {
            alpha -= Time.deltaTime * fadeSpeed;
            if (alpha <= 0f)
            {
                alpha = 0f;
                fadingIn = true;
            }
        }

        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}
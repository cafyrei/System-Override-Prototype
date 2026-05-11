using UnityEngine;

public class ShieldFade : MonoBehaviour
{
    public Renderer shieldRenderer;
    public float alpha = 0.3f;

    void Start()
    {
        Color c = shieldRenderer.material.color;
        c.a = alpha;
        shieldRenderer.material.color = c;
    }
}
using System;
using UnityEngine;

public class MachineLighjt : MonoBehaviour
{
    public event Action OnLightChanged;

    [SerializeField] Renderer lightRenderer;
    [SerializeField] Color activatedColor = Color.yellow;

    public bool IsActivated { get; private set; }

    void Awake()
    {
        if (lightRenderer == null)
            lightRenderer = GetComponent<Renderer>();
    }

    public void ActivateLight()
    {
        if (IsActivated) return;

        IsActivated = true;
        lightRenderer.material.color = activatedColor;

        OnLightChanged?.Invoke();
    }
}
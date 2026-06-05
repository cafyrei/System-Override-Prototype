using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(CanvasRenderer))]
public class UILineRenderer : Graphic
{
    [Header("Line Settings")]
    public float thickness = 6f;
    
    private List<Vector2> points = new List<Vector2> { Vector2.zero, Vector2.zero };

    // --- FIX FOR VIEWPORT CLIPPING ---
    protected override void Awake()
    {
        base.Awake();
        // Disables old legacy rendering pass to allow modern RectMask2D calculation
        useLegacyMeshGeneration = false; 
    }

    // This tells the Unity UI system to provide the masked version of the UI shader
    public override Texture mainTexture => material != null ? material.mainTexture : base.mainTexture;

    public override void Rebuild(CanvasUpdate update)
    {
        base.Rebuild(update);
        if (canvasRenderer != null && update == CanvasUpdate.PreRender)
        {
            // Forces layout matrices to refresh bounding edges when scrolling happens
            UpdateGeometry(); 
        }
    }
    // ----------------------------------

    public void SetPositions(Vector2 start, Vector2 end)
    {
        points[0] = start;
        points[1] = end;
        SetVerticesDirty(); 
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (points == null || points.Count < 2) return;

        Vector2 start = points[0];
        Vector2 end = points[1];

        Vector2 dir = (end - start).normalized;
        Vector2 perpendicular = new Vector2(-dir.y, dir.x) * (thickness / 2f);

        UIVertex v0 = UIVertex.simpleVert;
        v0.position = start - perpendicular;
        v0.color = color;

        UIVertex v1 = UIVertex.simpleVert;
        v1.position = start + perpendicular;
        v1.color = color;

        UIVertex v2 = UIVertex.simpleVert;
        v2.position = end + perpendicular;
        v2.color = color;

        UIVertex v3 = UIVertex.simpleVert;
        v3.position = end - perpendicular;
        v3.color = color;

        vh.AddVert(v0);
        vh.AddVert(v1);
        vh.AddVert(v2);
        vh.AddVert(v3);

        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }
}
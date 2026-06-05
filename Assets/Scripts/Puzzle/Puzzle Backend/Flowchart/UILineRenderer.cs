using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(CanvasRenderer))]
public class UILineRenderer : Graphic
{
    [Header("Line Settings")]
    public float thickness = 6f;
    
    private List<Vector2> points = new List<Vector2> { Vector2.zero, Vector2.zero };

    public override Texture mainTexture => s_WhiteTexture != null ? s_WhiteTexture : base.mainTexture;

    protected override void Awake()
    {
        base.Awake();
        useLegacyMeshGeneration = false; 
    }

    public override void Rebuild(CanvasUpdate update)
    {
        base.Rebuild(update);
        if (canvasRenderer != null && update == CanvasUpdate.PreRender)
        {
            UpdateGeometry(); 
        }
    }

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

        Color startColor = new Color(0f, 0f, 0f, 1f); 
        Color endColor = new Color(1f, 1f, 1f, 1f); 

        UIVertex v0 = UIVertex.simpleVert;
        v0.position = start - perpendicular;
        v0.color = startColor;
        v0.uv0 = Vector2.zero;

        UIVertex v1 = UIVertex.simpleVert;
        v1.position = start + perpendicular;
        v1.color = startColor;
        v1.uv0 = Vector2.up;

        UIVertex v2 = UIVertex.simpleVert;
        v2.position = end + perpendicular;
        v2.color = endColor;
        v2.uv0 = Vector2.one;

        UIVertex v3 = UIVertex.simpleVert;
        v3.position = end - perpendicular;
        v3.color = endColor;
        v3.uv0 = Vector2.right;

        vh.AddVert(v0);
        vh.AddVert(v1);
        vh.AddVert(v2);
        vh.AddVert(v3);

        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }
}
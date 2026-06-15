using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RailgunBeamFade : MonoBehaviour
{
    [SerializeField] private float duration = 0.1f;

    private LineRenderer lr;
    private float timer;

    private float startWidth;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        startWidth = lr.startWidth;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float t = timer / duration;

        float width = Mathf.Lerp(startWidth, 0f, t);

        lr.startWidth = width;
        lr.endWidth = width;

        if (t >= 1f)
            Destroy(gameObject);
    }
}
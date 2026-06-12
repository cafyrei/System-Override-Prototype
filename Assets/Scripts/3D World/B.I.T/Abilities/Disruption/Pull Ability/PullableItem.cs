using System.Collections;
using UnityEngine;

public class PullableItem : MonoBehaviour, IPullable
{
    [SerializeField] private float pullSpeedMultiplier = 1f;

    public void Pull(Vector3 center, float force)
    {
        StopAllCoroutines();
        StartCoroutine(MoveToCenter(center, force));
    }

    private IEnumerator MoveToCenter(Vector3 center, float force)
    {
        float time = 0f;
        float duration = 0.3f;
        Vector3 startPosition = transform.position;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            transform.position = Vector3.Lerp(startPosition, center, t * pullSpeedMultiplier * (force * 0.1f));
            yield return null;
        }
    }
}
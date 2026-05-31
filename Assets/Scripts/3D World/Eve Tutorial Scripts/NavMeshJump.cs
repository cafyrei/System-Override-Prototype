using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class NavMeshJump : MonoBehaviour
{
    NavMeshAgent agent;
    bool jumping;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoTraverseOffMeshLink = false;
    }

    void Update()
    {
        if (!jumping && agent.isOnOffMeshLink)
        {
            StartCoroutine(Jump());
        }
    }

    IEnumerator Jump()
    {
        jumping = true;

        OffMeshLinkData data = agent.currentOffMeshLinkData;

        Vector3 startPos = agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * agent.baseOffset;

        float duration = 0.6f;   // smoother for tutorial robot
        float height = 2f;

        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * height;

            agent.transform.position = pos;

            time += Time.deltaTime;
            yield return null;
        }

        agent.transform.position = endPos;

        agent.CompleteOffMeshLink();

        jumping = false;
    }
}
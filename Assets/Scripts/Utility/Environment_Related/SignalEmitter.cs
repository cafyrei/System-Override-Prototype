using UnityEngine;

public class SignalEmitter : MonoBehaviour
{
    [SerializeField] private LineRenderer line;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxDistance = 50f;
    [SerializeField] private LayerMask hitLayers;
    private SignalReceiver currentReceiver;

    void Awake()
    {
        line.enabled = false;
    }

    void Update()
    {
        if (!line.enabled)
            return;

        line.SetPosition(0, firePoint.position);

        Ray ray = new Ray(firePoint.position, firePoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitLayers))
        {
            line.SetPosition(1, hit.point);

            SignalReceiver receiver = hit.collider.GetComponent<SignalReceiver>();

            if (receiver != null)
            {
                // Switched to a different receiver
                if (currentReceiver != receiver)
                {
                    if (currentReceiver != null)
                        currentReceiver.StopReceivingSignal();

                    currentReceiver = receiver;
                    currentReceiver.ReceiveSignal();
                }
            }
            else
            {
                if (currentReceiver != null)
                {
                    currentReceiver.StopReceivingSignal();
                    currentReceiver = null;
                }
            }
        }
        else
        {
            line.SetPosition(1, firePoint.position + firePoint.forward * maxDistance);

            if (currentReceiver != null)
            {
                currentReceiver.StopReceivingSignal();
                currentReceiver = null;
            }
        }
    }

    public void EnableSignal()
    {
        line.enabled = true;
    }

    public void DisableSignal()
    {
        line.enabled = false;

        if (currentReceiver != null)
        {
            currentReceiver.StopReceivingSignal();
            currentReceiver = null;
        }
    }
}
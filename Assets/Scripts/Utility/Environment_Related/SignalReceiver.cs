using System;
using UnityEngine;

public class SignalReceiver : MonoBehaviour
{
    public bool IsReceivingSignal { get; private set; }
    [SerializeField] GameObject relayBarrier;

    public void ReceiveSignal()
    {
        if (IsReceivingSignal)
            return;

        IsReceivingSignal = true;
        relayBarrier.SetActive(false);
    }

    public void StopReceivingSignal()
    {
        if (!IsReceivingSignal)
            return;

        IsReceivingSignal = false;

        Debug.Log("Signal OFF");

        relayBarrier.SetActive(true);

    }
}
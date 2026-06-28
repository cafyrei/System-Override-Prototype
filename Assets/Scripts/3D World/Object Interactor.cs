using System.Collections;
using UnityEngine;

public class ObjectInteractor : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("Interacted with object: " + gameObject.name);
        Debug.Log(Random.Range(0,100));
    }
}

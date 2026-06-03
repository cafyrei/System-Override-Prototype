using UnityEngine;

public class DummyManager : MonoBehaviour
{
    public int remainingDummies = 7;

    public void OnDummyDestroyed()
    {
        remainingDummies--;

        Debug.Log("Remaining Dummies: " + remainingDummies);

        if (remainingDummies <= 0)
        {
            EnemyAI.isActive = true;
        }
    }
    
}
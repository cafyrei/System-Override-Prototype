using UnityEngine;

public abstract class Ability : MonoBehaviour
{
    public float cooldown;
    protected float lastUseTime;

    public bool CanUse()
    {
        return Time.time >= lastUseTime + cooldown;
    }

    public virtual void Execute()
    {
        lastUseTime = Time.time;
    }
}

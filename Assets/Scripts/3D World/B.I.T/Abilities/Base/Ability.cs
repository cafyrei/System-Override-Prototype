using UnityEngine;

public abstract class Ability : MonoBehaviour
{
    public float cooldown;
    protected float lastUseTime;

    protected virtual void Awake()
    {
    lastUseTime = -cooldown;
    }
    
    public bool CanUse()
    {
        return Time.time >= lastUseTime + cooldown;
    }

    public virtual void Execute()
    {
        lastUseTime = Time.time;
    }

    public float GetRemainingCooldown()
    {
        float remaining = (lastUseTime + cooldown) - Time.time;

        return Mathf.Clamp(remaining, 0f, cooldown);
    }
}

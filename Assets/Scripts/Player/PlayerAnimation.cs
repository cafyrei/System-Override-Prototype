using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public enum State
    {
        Idle, Walk, Run, Shoot, Death, Jump
    }

    public Dictionary<State, bool> Checks = new();

    void Update()
    {
        CheckCurrentAnimationState();
    }

    void CheckCurrentAnimationState()
    {
        var baseLayer = animator.GetCurrentAnimatorStateInfo(0);

        // Booleans to check the current animation
        Checks[State.Idle] = baseLayer.IsName("Idle");
        Checks[State.Walk] = baseLayer.IsName("Walk W") | baseLayer.IsName("Walk S");
        Checks[State.Jump] = baseLayer.IsName("Jump");
        Checks[State.Run] = baseLayer.IsName("Run");
        Checks[State.Shoot] = baseLayer.IsName("Shoot");
        Checks[State.Death] = baseLayer.IsName("Death");
    }
}

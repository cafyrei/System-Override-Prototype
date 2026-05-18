using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public enum State
    {
        Idle, Walk, Run, Attack1, Attack2, Hazed, Death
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
        Checks[State.Walk] = baseLayer.IsName("Walk");
        Checks[State.Run] = baseLayer.IsName("Run");
        Checks[State.Attack1] = baseLayer.IsName("Attack1");
        Checks[State.Attack2] = baseLayer.IsName("Attack2");
        Checks[State.Hazed] = baseLayer.IsName("Hazed");
        Checks[State.Death] = baseLayer.IsName("Death");
    }
}

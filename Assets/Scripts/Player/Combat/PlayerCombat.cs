using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    PlayerInputHandler input;
    Animator animator;
    public float attackSpeed = 1f;

    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (input.Attack)
        {
            animator.SetTrigger("Shoot");
        }
    }
}
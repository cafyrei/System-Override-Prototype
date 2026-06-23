using System;
using System.Collections;
using UnityEngine;

public class DashAbility : ActiveAbility
{
    public float dashForce = 50f;
    private PlayerMovement playerMovement;
    [SerializeField] AudioClip dashSound;

    [SerializeField] private Animator animator;


    protected override void Awake()
    {
        base.Awake();
        cooldown = 5f;
    }

    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();

        if (playerMovement == null)
            Debug.LogError("PlayerMovement not found!");

    }

    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
        if (movement == null) return;

        if (input.Ability1Tap && CanUse())
        {
            SoundManager.PlaySound(SoundType.DASH_ABILITY);
            animator.SetTrigger("Dash");

            Vector3 dashDir = movement.GetMoveDirection();

            dashDir.y = 0f;

            if (dashDir.sqrMagnitude < 0.001f)
            {
                dashDir = movement.transform.forward;
                dashDir.y = 0f;
            }

            dashDir.Normalize();

            movement.AddExternalVelocity(dashDir * dashForce);
            Execute();
        }
    }
}
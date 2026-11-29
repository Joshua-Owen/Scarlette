

using System;

public class GroundedState : PlayerState
{
    public GroundedState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }

    public override void Update()
    {      
        player.Movement.HandleGroundGravity();
        
    }

    protected bool TryGroundedTransitions()
    {
        if (!player.Grounded.IsGrounded && !player.isOnSlope)
        {
            return Go(stateMachine.fallState);
        }
        if (player.Inputs.JumpPressed)
        {
            return Go(stateMachine.jumpState);
        }
        if (player.Inputs.DodgePressed)
        {
            return Go(stateMachine.dodgeState);
        }
        if (player.Inputs.HackPressed && CanHackTarget())
        {
            return Go(stateMachine.hackState);
        }

        return false;
    }
    bool CanHackTarget()
    {
        var target = player.TargetFndr.currentTarget;
        return player.TargetFndr.isLockedOn && target != null && target.GetComponent<HackableObject>() != null;
    }
    protected bool Go(PlayerState next)
    {
        stateMachine.ChangeState(next);
        return true;
    }

    public override void Exit()
    {
        base.Exit();
    }
}
using UnityEngine;

public class IdleState : GroundedState
{
    public IdleState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //Debug.Log("Entered Idle");
        player.Anim.animator.CrossFade("Grounded Movement",0.1f);
    }

    public override void Update()
    {
        base.Update();
        player.Movement.HandleIdleMovement();
        //Debug.Log("Updating Idle");
        
        if(TryGroundedTransitions()) return;

        
        if(player.isOnSlope) 
        { 
            Go(stateMachine.slopeState); 
        }
        
        if (player.isMoving)
        {
            Go(stateMachine.moveState);
        }
        if(player.Inputs.hasLightAttackInput ||  player.Inputs.hasHeavyAttackInput)
        {
            Go(stateMachine.comboState);
            return;
        }
        if(player.Inputs.hasDashAttackInput && !player.isHitBoxOpen)
        {
            Go(stateMachine.dashAttackState);
        }

    }

    public override void Exit()
    {
        base.Exit();
    }
}
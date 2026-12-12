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
         player.Movement.HandleIdleMovement();
    }

    public override void Update()
    {
        base.Update();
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
        if(player.Inputs.hasLightAttackInput ||  player.Inputs.hasHeavyAttackInput || player.Inputs.hasDashAttackInput)
        {
            Go(stateMachine.comboState);
            return;
        }
        /*if(player.Inputs.hasDashAttackInput && !player.isHitBoxOpen)
        {
            Go(stateMachine.dashAttackState);
        }*/

    }

    public override void Exit()
    {
        base.Exit();
    }
}
using UnityEngine;

public class MoveState : GroundedState
{
    public MoveState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }          
    public override void Enter()
    {
        base.Enter();
        //Debug.Log("Entered Moving");
        player.Anim.animator.CrossFade("Grounded Movement",0.1f);

    }

    public override void Update()
    {
        base.Update();  
        player.Move();
        player.Movement.HandleRotation();
        //Debug.Log("Updating Moving");

        if(TryGroundedTransitions()) return;

        if(player.isOnSlope) 
        { 
            Go(stateMachine.slopeState); 
        }

        if (player.Movement.currentSpeed == 0)
        {
           Go(stateMachine.idleState);
        }
         if(player.Inputs.hasLightAttackInput ||  player.Inputs.hasHeavyAttackInput || player.Inputs.hasDashAttackInput)
        {
            Go(stateMachine.comboState);
            return;
        }
        /* if(player.Inputs.hasDashAttackInput && !player.isHitBoxOpen)
        {
            Go(stateMachine.dashAttackState);
            return;
        }*/
       
    }


    public override void Exit()
    {
        base.Exit();
    }
}
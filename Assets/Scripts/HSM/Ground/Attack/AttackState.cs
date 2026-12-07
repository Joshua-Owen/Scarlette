
using  UnityEngine;

public class AttackState : GroundedState
{
    public AttackState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.Combat.StartCombo();
        PlayCurrentAttack();
    }

    public override void Update()
    {
        base.Update();

        player.Movement.HandleIdleMovement();
        var combat = player.Combat;
        combat.Tick(player.Inputs.attackInput);

        if( combat.attackBuffered && combat.inChainWindow && combat.HasNextAttack)
        {
            combat.NextAttack();
            PlayCurrentAttack();
            return;
        }  
        if (combat.IsFinished)
        {
         
            Go(player.isMoving ? stateMachine.moveState : stateMachine.idleState);
        }
      
    }

    void PlayCurrentAttack()
    {
        //Debug.Log($"animation = {player.Combat.Current.animationState}");
        player.Anim.animator.CrossFade(player.Combat.Current.animationState.name, 0.05f,1);
    }


}
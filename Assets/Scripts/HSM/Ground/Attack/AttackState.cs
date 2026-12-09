
using NUnit.Framework;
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
        player.Movement.FaceAttackDirection();
        PlayCurrentAttack();
    }

    public override void Update()
    {
        base.Update();
        player.Movement.HandleIdleMovement();
        player.Movement.HandleMovementSetUp();
        if (player.Combat.attackTimer < 0.15f)
        {
            player.Movement.HandleRotation(1200f);
            
        }
        var combat = player.Combat;
        combat.AttackTick(player.Inputs.attackInput);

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
        var attack = player.Combat.Current;
        player.Anim.animator.SetFloat("AttackSpeed", attack.speed);
        player.Anim.animator.CrossFade(player.Combat.Current.animationState.name, 0.05f,1);
       
    }
    public override void Exit()
    {
        base.Exit();
        player.Anim.HitboxClose();
    }

}
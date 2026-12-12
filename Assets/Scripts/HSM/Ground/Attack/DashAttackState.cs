using UnityEngine;

public class DashAttackState : GroundedState
{
    public DashAttackState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }

    public override void Enter()
    {
        base.Enter();

       // var attack= player.Combat.dashAttack;
        //float duration = attack.animationState.length / attack.speed;
        PlayDashAttack();
    }

    public override void Update()
    {
        base.Update();
        /*player.Dash();
        if(!player.Movement.isDashing)
        {
            Go(stateMachine.idleState);
            return;
        }*/
    }

    private void PlayDashAttack()
    {

        var attack = player.Combat.dashAttack;
        player.Anim.animator.SetFloat("AttackSpeed", attack.speed);
        player.Anim.animator.CrossFade(player.Combat.dashAttack.animationState.name, 0.05f,1);
    }
}
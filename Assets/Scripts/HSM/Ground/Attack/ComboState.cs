
public class ComboState : GroundedState
{
    public ComboState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        var attackType = player.Inputs.hasDashAttackInput ? AttackType.Dash 
            : (player.Inputs.hasLightAttackInput ? AttackType.Light : AttackType.Heavy);
        
        if(!player.Combat.StartCombo(attackType))
        {
            Go(player.isMoving ? stateMachine.moveState : stateMachine.idleState);
            return;
        }
        //player.Combat.StartCombo(attackType);
        
        player.Movement.FaceAttackDirection();
        PlayCurrentAttack(); 
        
    }
    

    public override void Update()
    {
        base.Update();
        var attack = player.Combat.Current;
        float t = player.Combat.attackTimer / player.Combat.attackDuration;
        player.Movement.HandleMovementSetUp();

        if (t >= attack.lungeStart && t <= attack.lungeEnd)
        {
            player.Movement.HandleAttackLunge(attack.lungeSpeed);
        }
        else
        {
            player.Movement.HandleIdleMovement(attack.type == AttackType.Dash ? player.Movement.dashDecel : null);
        }
        if (player.Combat.attackTimer < 0.15f)
        {
            player.Movement.HandleRotation(1200f);
            
        }
        var combat = player.Combat;
        combat.AttackTick(player.Inputs.hasLightAttackInput, player.Inputs.hasHeavyAttackInput, player.Inputs.hasDashAttackInput);

        // if(!player.Stamina.EnoughStamina(attack.stamina))
        // {
        //      Go(player.isMoving ? stateMachine.moveState : stateMachine.idleState);
        //      return;
        // }
       
        if( combat.attackBuffered && combat.inChainWindow && combat.HasNextAttack)
        {
            if(combat.NextAttack())
            {
                PlayCurrentAttack();
                return;
                
            }
        }  
        if (combat.IsFinished)
        {
        
            Go(player.isMoving ? stateMachine.moveState : stateMachine.idleState);
        }
         /*if(player.Inputs.hasDashAttackInput && !player.isHitBoxOpen)
        {
            Go(stateMachine.dashAttackState);
            */
         
        
      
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
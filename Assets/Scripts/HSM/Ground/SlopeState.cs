public class SlopeState : GroundedState
{
    public SlopeState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }
    public override void Enter()
    {
    }
    public override void Update()
    {
        base.Update();
        player.Movement.HandleMovementSetUp();
        player.Movement.HandleSlopeSlide();
        player.Movement.HandleGroundGravity();
        if (TryGroundedTransitions()) return;
        if (!player.isOnSlope) 
        {
            Go(stateMachine.idleState);
        }
    }

    public override void Exit()
    {
        
    }
}

public class HackState : GroundedState
{
    public HackState(PlayerStateMachine stateMachine, PlayerController player) : base(stateMachine, player)
    {
    }
    public override void Enter()
{
    player.TargetFndr.canSwitchTargets = false;
    player.HackController.SetCurrentTarget();
    player.Hack.ShowComboListUI();
    player.Hack.HackUI.SetActive(true);
}

public override void Update()
{
    player.Move();
    player.Movement.HandleRotation();
    player.Hack.HandleHackValidation();

    bool leaving = player.Inputs.HackReleased || !player.TargetFndr.isLockedOn;
    if (leaving && !player.Hack.isShowingResult)
        stateMachine.ChangeState(player.isMoving ? stateMachine.moveState : stateMachine.idleState);
}

public override void Exit()
{
    player.Hack.HackUI.SetActive(false);
    player.HackController.ClearSequence();
    player.Hack.ClearSequenceUI(player.Hack.sequenceContainer);
    player.Hack.ClearSequenceUI(player.Hack.comboListContainer);
    player.TargetFndr.canSwitchTargets = true;
}
}
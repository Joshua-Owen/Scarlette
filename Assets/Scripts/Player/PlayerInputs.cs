
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    InputAction moveAction, JumpAction, lookAction, lockOnAction, 
    switchTargetLeftAction, switchTargetRightAction, dodgeAction, 
    hackAction, hackInputAction, HackConfirmAction, lightAttackAction, dashAttackAction, heavyAttackAction;
    
    public Vector2 MoveInput {get; private set;}
    public Vector2 LookInput {get; private set;}
    public bool JumpPressed {get; private set;}
    public bool LockOnPressed {get; private set;}
    public bool SwitchTargetInputLeft {get; private set;}
    public bool SwitchTargetInputRight {get; private set;}
    public bool DodgePressed {get; private set;}
    public bool HackPressed {get; private set;}
    public bool HackReleased {get; private set;}
    public bool HackConfirm {get; private set;}
    public Vector2 HackInput { get; private set;}
    public bool hasLightAttackInput { get; private set;}
    public bool hasDashAttackInput { get; private set;}
    public bool hasHeavyAttackInput { get; private set;}
    [SerializeField] float heavyHoldThreshold = 0.25f;
    float heavyHoldTime;
    bool heavyWasHeld;
    bool heavyDashTriggered;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        JumpAction = InputSystem.actions.FindAction("Player/Jump");
        lookAction = InputSystem.actions.FindAction("Player/Look");
        lockOnAction = InputSystem.actions.FindAction("Target/LockOn");
        switchTargetLeftAction = InputSystem.actions.FindAction("Target/SwitchTargetLeft");
        switchTargetRightAction = InputSystem.actions.FindAction("Target/SwitchTargetRight");
        dodgeAction = InputSystem.actions.FindAction("Player/Dodge");
        hackAction = InputSystem.actions.FindAction("Hack/Hack");
        hackInputAction = InputSystem.actions.FindAction("Hack/HackInput");
        lightAttackAction = InputSystem.actions.FindAction("Player/L.Attack");
        dashAttackAction = InputSystem.actions.FindAction("Player/D.Attack");
        heavyAttackAction = InputSystem.actions.FindAction("Player/H.Attack");
        HackConfirmAction = InputSystem.actions.FindAction("Hack/HackConfirm");

        moveAction?.Enable();
        JumpAction?.Enable();
        lookAction?.Enable();
        lockOnAction?.Enable();
        switchTargetLeftAction?.Enable();
        switchTargetRightAction?.Enable();
        dodgeAction?.Enable();
        hackAction?.Enable();
        hackInputAction?.Enable();
        lightAttackAction?.Enable();
        dashAttackAction?.Enable();
        heavyAttackAction?.Enable();
        HackConfirmAction?.Enable();
    }

    void Update()
    {
        ReadMovementInput();
        ReadJumpInput();
        ReadLookInput();
        ReadLockOnInput();
        ReadSwitchTargetInputLeft();
        ReadSwitchTargetInputRight();
        ReadDodgeInput();
        ReadHackToggle();
        ReadHackInput();
        ReadLightAttackInput();
        ReadHeavyAttackInput();
        ReadDashAttackInput();
        ReadHackConfirmAction();
    }

    void ReadMovementInput() => MoveInput = moveAction.ReadValue<Vector2>();

    void ReadJumpInput() => JumpPressed = JumpAction.WasPressedThisFrame();

    void ReadLookInput() => LookInput = lookAction.ReadValue<Vector2>();

    void ReadLockOnInput() => LockOnPressed = lockOnAction.WasPressedThisFrame();
    
    void ReadSwitchTargetInputLeft() => SwitchTargetInputLeft = switchTargetLeftAction.WasPerformedThisFrame();
    void ReadSwitchTargetInputRight() => SwitchTargetInputRight = switchTargetRightAction.WasPressedThisFrame();
    void ReadDodgeInput() => DodgePressed = dodgeAction.WasPressedThisFrame();
    void ReadLightAttackInput() => hasLightAttackInput = lightAttackAction.WasPressedThisFrame();
    void ReadDashAttackInput() => hasDashAttackInput |= dashAttackAction.WasPerformedThisFrame();
    void ReadHeavyAttackInput()
    {
        hasHeavyAttackInput = false;
        hasDashAttackInput = false;

        if (heavyAttackAction.WasPressedThisFrame())
        {
            heavyHoldTime = 0f;
            heavyWasHeld = false;
            heavyDashTriggered = false;
        }

        if (heavyAttackAction.IsPressed())
        {
            heavyHoldTime += Time.deltaTime;

            if (heavyHoldTime >= heavyHoldThreshold && !heavyDashTriggered)
            {
                heavyWasHeld = true;
                heavyDashTriggered = true;
                hasDashAttackInput = true;
            }
        }

        if (heavyAttackAction.WasReleasedThisFrame())
        {
            if (!heavyWasHeld)
            {
                hasHeavyAttackInput = true;
            }

            heavyHoldTime = 0f;
            heavyWasHeld = false;
            heavyDashTriggered = false;
        }
    }


    void ReadHackToggle()
    {
        //HackPressed = hackAction.ReadValue<float>() >= 0.5;
        //HackReleased = hackAction.ReadValue<float>() < 0.5;
        HackPressed = hackAction.WasPressedThisFrame();
        HackReleased = hackAction.WasReleasedThisFrame() || hackAction.ReadValue<float>() < 0.5;
        //HackInProgress = hackAction.IsInProgress();

    }

    void ReadHackInput()
    {
        HackInput = Vector2.zero;
        if(hackInputAction.WasPressedThisFrame())
        {
            HackInput = hackInputAction.ReadValue<Vector2>();

        }

    }

    public void ReadHackConfirmAction() => HackConfirm = HackConfirmAction.WasPressedThisFrame();



}
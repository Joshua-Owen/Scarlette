using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [System.NonSerialized] public PlayerState currentState;
    private PlayerController player;
    PlayerState pending;

    [System.NonSerialized] public IdleState idleState;
    [System.NonSerialized] public MoveState moveState;
    [System.NonSerialized] public GroundedState groundedState;
    [System.NonSerialized] public AirbourneState airbourneState;
    [System.NonSerialized] public FallState fallState;
    [System.NonSerialized] public JumpState jumpState;
    [System.NonSerialized] public SlopeState slopeState;
    [System.NonSerialized] public DodgeState dodgeState;
    [System.NonSerialized] public HackState hackState;
    [System.NonSerialized] public ComboState comboState;
    [System.NonSerialized] public DashAttackState dashAttackState;

    
    private void Awake()
    {
        player =  GetComponent<PlayerController>();

        idleState = new IdleState(this, player);
        moveState =  new MoveState(this, player);
        groundedState =  new GroundedState(this, player);
        airbourneState =  new AirbourneState(this, player);
        fallState = new FallState(this, player);
        jumpState = new JumpState(this, player);
        slopeState = new SlopeState(this, player);
        dodgeState = new DodgeState(this, player);
        hackState = new HackState(this, player);
        comboState = new ComboState(this, player);
        dashAttackState = new DashAttackState(this, player);
    }

    private void Start()
    {
        ChangeState(idleState);
    }

    public void RequestState(PlayerState s) => pending ??= s;
    
    private void Update()
    {
        currentState?.Update();
        if (pending != null) 
        {
            var s = pending; pending = null; 
            ChangeState(s); 
        }
    }

    public void ChangeState(PlayerState nextState)
    {
        currentState?.Exit();

        currentState = nextState;

        currentState.Enter();
        //Debug.Log($"Current State : {currentState}");
    }
}


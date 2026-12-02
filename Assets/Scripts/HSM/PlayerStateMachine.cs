using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerState currentState;
    private PlayerController player;
    PlayerState pending;

    [System.NonSerialized] public IdleState idleState;
    public MoveState moveState;
    public GroundedState groundedState;
    public AirbourneState airbourneState;
    public FallState fallState;
    public JumpState jumpState;
    public SlopeState slopeState;
    public DodgeState dodgeState;
    public HackState hackState;
    public AttackState attackState;

    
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
        attackState = new AttackState(this, player);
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


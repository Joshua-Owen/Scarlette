using System.Collections;
using System.Reflection.Metadata;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerInputs playerInputs;
    public PlayerInputs Inputs => playerInputs;
    [SerializeField] CharacterController cc;
    [SerializeField] PlayerMovement playerMovement;
    public PlayerMovement Movement => playerMovement;
    [SerializeField] PlayerGrounded playerGrounded;
    public PlayerGrounded Grounded => playerGrounded;    
    [SerializeField] PlayerStateMachine playerStateMachine;
    public PlayerStateMachine PlayerSM => playerStateMachine;
    [SerializeField] PlayerHack playerHack;
    public PlayerHack Hack => playerHack;
    [SerializeField] PlayerHackController playerHackController;
    public PlayerHackController HackController => playerHackController;
    [SerializeField] TargetFinder targetFinder;
    public TargetFinder TargetFndr => targetFinder;
    [SerializeField] PlayerAnim playerAnim;
    public PlayerAnim Anim => playerAnim;
    [SerializeField] PlayerCombat playerCombat;
    public PlayerCombat Combat => playerCombat;
    [SerializeField] Hitbox weaponHitBox;
    
    public bool isGrounded;
    public bool isMoving;
    public bool isNotMoving;
    public bool isOnSlope;
    public bool isJumping;
    public bool isHitBoxOpen;

    public Vector3 idleVelocity;
    void Start()
    {
        idleVelocity = new Vector3(0, Movement.velocity.y, 0);
    }
    void Update()
    {

        playerGrounded.HandleGroundCheck();
       // Movement.HandleMovementSetUp();
        isMoving = Inputs.MoveInput.sqrMagnitude > 0.1f && !Movement.isLunging;
        isNotMoving = Movement.currentSpeed < 0.1f;
        isOnSlope = Grounded.IsOnSteepSlope;
        isGrounded = Grounded.IsGrounded;
        isJumping = PlayerSM.currentState == PlayerSM.jumpState ? true : false;   
        isHitBoxOpen = weaponHitBox.isHitBoxOpen;

       // if ((isMoving && PlayerSM.currentState != PlayerSM.comboState) || Movement.isLunging)
            cc.Move(Movement.velocity * Time.deltaTime);


    }

    public void Move()
    {
        Movement.HandleMovementSetUp();
        Movement.HandleGroundedMovement();
    }

    public void Dodge()
    {
        if(!Movement.isDodging)
        {
            Movement.StartDodge();
        }
        if (Movement.isDodging)
        {
            Movement.HandleDodge();
        }
    }
    /*public void Dash()
    {
        if(!Movement.isDashing)
        {
            Movement.StartDash();
        }
        if (Movement.isDashing)
        {
            Movement.HandleDash();
        }
    }*/
    
    public void Gravity()
    {
       // playerMovement.HandleGravity();
    }


}
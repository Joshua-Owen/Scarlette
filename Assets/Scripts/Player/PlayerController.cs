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
    [SerializeField, Min(0f)] private float weaponOutTimeAfterAttack = 2f;
    private bool isHandlingAttackAnimationLayer;
    
    public bool isGrounded;
    public bool isMoving;
    public bool isNotMoving;
    public bool isOnSlope;
    public bool isJumping;
    public Vector3 idleVelocity;
    void Start()
    {
        idleVelocity = new Vector3(0, Movement.velocity.y, 0);
    }
    void Update()
    {
        playerGrounded.HandleGroundCheck();
       // Movement.HandleMovementSetUp();
        isMoving = Inputs.MoveInput.sqrMagnitude > 0.1f;
        isNotMoving = Movement.currentSpeed < 0.1f;
        isOnSlope = Grounded.IsOnSteepSlope;
        isGrounded = Grounded.IsGrounded;
        isJumping = PlayerSM.currentState == PlayerSM.jumpState ? true : false;   
        cc.Move(Movement.velocity * Time.deltaTime);

        if (PlayerSM.currentState == PlayerSM.attackState && !isHandlingAttackAnimationLayer)
        {
            isHandlingAttackAnimationLayer = true;
            StartCoroutine(HandleAttackAnimationLayer());
        }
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
    private IEnumerator HandleAttackAnimationLayer()
    {
        Anim.animator.SetLayerWeight(1, 1);
        float transitionTime = 1f;
        float elapsed = 0f;
        while (elapsed < weaponOutTimeAfterAttack)
        {
            if (PlayerSM.currentState == PlayerSM.attackState)
            {
                elapsed = 0f;
            }
            else
            {
                elapsed += Time.deltaTime;
            }

            yield return null;
        }
        while (transitionTime >= 0)
        {
            transitionTime -= Time.deltaTime * 2;
            Anim.animator.SetLayerWeight(1, Mathf.Clamp01(transitionTime));

            yield return null;
            
        }
         Anim.animator.SetLayerWeight(1, 0f);
        isHandlingAttackAnimationLayer = false;
    }
    public void Gravity()
    {
       // playerMovement.HandleGravity();
    }


}
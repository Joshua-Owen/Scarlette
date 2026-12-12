
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{    
    [SerializeField] PlayerGrounded playerGrounded;
    PlayerInputs input;
    Transform cameraTransform;
    TargetFinder targetFinder;
    Vector3 InputCameraDirection;
    Vector3 dodgeDirection;
    float dodgeTimer;
    
    

    

   
    [Header("Movement")]
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float acceleration = 10f;
    [SerializeField] float deceleration = 20f;
    [SerializeField] float AttackRotationSpeed = 540f;
    [SerializeField] float rotationSpeed = 540f;
    [SerializeField] float airRotationSpeed = 54f;
    [SerializeField] float groundGravity = -2f;


    [Header("Jump/Air")]
    [SerializeField] float jumpHeight = 2f;
    const float GRAVITY = -9.81f * 2;

  
    public float currentSpeed;
    [Header("Slope")]
    [SerializeField] float slideSpeed = 5f;
    [SerializeField] float slopeSteerSpeed = 2.5f;
    [SerializeField] float slopeAcceleration = 30f;
    bool isOnSteepSlope;

    [Header("Dodge")]
    [SerializeField] float dodgeSpeed = 10;
    [SerializeField] float dodgeDuration = 0.5f;

    public Vector3 velocity;
    public Vector3 DesiredDirection;
    public Vector3 inputDirection;
    public bool isDodging;
    public float aircontrol = 0.5f;
    [Header("Dash")]
    public bool isLunging;
    [SerializeField] float dashTimer;
    [SerializeField] Vector3 dashDirection;
    [SerializeField] float dashSpeed;
    public float dashDecel = 60f;
    
    void Start()
    {
        cameraTransform = Camera.main.transform;
        input = GetComponent<PlayerInputs>();
        targetFinder = cameraTransform.GetComponent<TargetFinder>();
    }



    void Update()
    {
        
    }
    #region movement    
    public void HandleMovementSetUp()
    {
        inputDirection = Vector3.ClampMagnitude(new Vector3(input.MoveInput.x, 0, input.MoveInput.y), 1f);
        InputCameraDirection = CameraRelative(input.MoveInput);
        
        if (InputCameraDirection.sqrMagnitude > 0.1f) 
        {
            DesiredDirection = InputCameraDirection;
            DesiredDirection.y  = 0;
        }
        
    }
    Vector3 CameraRelative(Vector2 move)
    {
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        
        return Vector3.ClampMagnitude(right * move.x + forward * move.y, 1f);
    }

    public void HandleRotation(float? speedOverride = null)
    {
        Vector3 facing; 
  
        bool LockedOn = targetFinder.currentTarget && targetFinder.isLockedOn;
        if (targetFinder.wasLockedOn && !LockedOn)
        {
            DesiredDirection = Vector3.zero;
        }
        targetFinder.wasLockedOn = LockedOn;
       
        
            facing = LockedOn ? 
                targetFinder.currentTarget.position - transform.position
                : DesiredDirection;
        

        facing.y = 0;
        if (facing.sqrMagnitude < 0.0001f) return;

        float  speed =  playerGrounded.IsGrounded ? rotationSpeed : airRotationSpeed;
        speed = speedOverride ?? speed;
        transform.rotation = Quaternion.RotateTowards( transform.rotation, Quaternion.LookRotation(facing), speed * Time.deltaTime);
     
         
    }

    public void HandleIdleMovement(float? decelerationOverride = null)
    {
        isLunging = false;
        
        var idle = new Vector3(0, velocity.y, 0);
        var decel = decelerationOverride ?? deceleration;
        velocity = Vector3.MoveTowards(velocity, idle, decel * Time.deltaTime);
        currentSpeed = 0;
    }
    public void HandleGroundedMovement()
    {

        DesiredDirection = Vector3.ProjectOnPlane(DesiredDirection, playerGrounded.groundHit.normal).normalized;
        

        HandleSpeed();

        Vector3 movement = DesiredDirection * currentSpeed;

        velocity.x = movement.x;
        velocity.z = movement.z;
    }

    private void HandleSpeed()
    {
        float target = InputCameraDirection.sqrMagnitude >= 0.1f ? maxSpeed : 0f;
        float rate = target > currentSpeed ? acceleration : deceleration;

        if(!playerGrounded.IsGrounded) rate *= aircontrol;
        
        currentSpeed = Mathf.MoveTowards(currentSpeed, target, rate * Time.deltaTime);
    }

    public void FaceAttackDirection()
    {
        if (targetFinder.isLockedOn) return;
        var attackDir = inputDirection;
        attackDir.y = 0;
        if(attackDir.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(attackDir), AttackRotationSpeed * Time.deltaTime);
        }
    }
   
#endregion
    public void HandleAirbourneMovement()
    {
        HandleSpeed();
        //aircontrol = isOnSteepSlope ? aircontrol : 0f;
        var current = new Vector3(velocity.x, 0, velocity.z);
        var target = DesiredDirection * currentSpeed;
        var result = Vector3.MoveTowards(current, target, aircontrol * Time.deltaTime);

        velocity.x = result.x;
        velocity.z = result.z;
    }

    #region Vertical Movement
    public void HandleGroundGravity()
    {
        float angle = Vector3.Angle(playerGrounded.groundHit.normal, Vector3.up);
        float amount = Mathf.InverseLerp(0f, 60f, angle);
        velocity.y = Mathf.Lerp(groundGravity, -10, amount);
    }
    
    public void HandleAirGravity()
    {
        velocity.y += GRAVITY * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, GRAVITY * 6f);
    }
    public void HandleJump() => velocity.y = Mathf.Sqrt(jumpHeight * -2f * GRAVITY);
        
    public void HandleSlopeSlide()
    {
        
        Vector3 normal = playerGrounded.groundHit.normal;
        Vector3 slideDir = Vector3.ProjectOnPlane(Vector3.down, normal).normalized;
        
        Vector3 across = Vector3.Cross(normal, slideDir).normalized;

        float steer = Mathf.Clamp(Vector3.Dot(InputCameraDirection, across), -1f, 1f);
        
        Vector3 target = slideDir * slideSpeed + across * steer * slopeSteerSpeed;
        velocity = Vector3.MoveTowards(velocity, target, slopeAcceleration * Time.deltaTime);
    }

    #endregion
    #region dodge

    public void HandleDodge()
    {
        

        dodgeTimer += Time.deltaTime;
        velocity.x = dodgeDirection.x * dodgeSpeed;
        velocity.z = dodgeDirection.z * dodgeSpeed;

        if(dodgeTimer >= dodgeDuration)
        {
            playerGrounded.distanceToGround -= 0.5f;
            isDodging = false; 
            velocity = Vector3.zero;
        }
    }

    public void StartDodge()
    {
        isDodging = true;
        dodgeTimer = 0f;

        playerGrounded.distanceToGround += 0.5f; 

       dodgeDirection = input.MoveInput.sqrMagnitude > 0.1f ?
        CameraRelative(input.MoveInput).normalized :
        -transform.forward;
    }
    #endregion

    #region attack movement
    /* public void HandleDash()
    {
        var dashClipLength = GetComponent<PlayerAnim>().animator.GetCurrentAnimatorStateInfo(1).length;

        dashTimer += Time.deltaTime;
        velocity.x = dashDirection.x * dashSpeed;
        velocity.z = dashDirection.z * dashSpeed;

        if(dashTimer >= dashDuration)
        {
            velocity = Vector3.zero;
        }
        if (dashTimer >= dashClipLength)
        {
            playerGrounded.distanceToGround -= 0.5f;
            isDashing = false; 
            
        }
    }

    public void StartDash()
    {
        isDashing = true;
        dashTimer = 0f;

        playerGrounded.distanceToGround += 0.5f; 

       dashDirection = transform.forward;
    }*/

    public void HandleAttackLunge(float speed)
    {
        isLunging = true;
        var target = targetFinder.currentTarget;
        var dir = transform.forward;
        if (target != null)
        {
            var stopDistance = GetComponent<CharacterController>().radius - target.GetComponent<CapsuleCollider>().radius + 0.2f;
            var toTarget = target.position - transform.position;
            toTarget.y = 0;
        
            if (toTarget.magnitude < stopDistance)
            {
                velocity.x = 0f;
                velocity.z = 0f;
                isLunging = false;
            }
        
            dir = toTarget.normalized;
        }

        velocity.x = dir.x * speed;
        velocity.z = dir.z * speed;

        
    }

    #endregion
}

using System.Collections;

using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    public Animator animator;
    [SerializeField] PlayerMovement playerMovement;
    public PlayerMovement Movement => playerMovement;
    [SerializeField] PlayerInputs playerInputs;
    public PlayerInputs Inputs => playerInputs;

    [SerializeField] PlayerController playerController;
    public PlayerController Controller => playerController;
    [SerializeField] Hitbox weaponHitBox;
    [SerializeField] PlayerCombat combat;

    [SerializeField, Min(0f)] private float weaponOutTimeAfterAttack = 2f;
    [SerializeField] GameObject SwordObject;
    private bool isHandlingAttackAnimationLayer;
    bool inAnAttackState;
    public float currentSpeed;
    public bool isJumping;
    public Vector3 moveDirection;
    void Start()
    {
        currentSpeed = 0;
    }
    void Update()
    {
        inAnAttackState = playerController.PlayerSM.currentState == playerController.PlayerSM.comboState || playerController.PlayerSM.currentState == playerController.PlayerSM.dashAttackState;
        currentSpeed = Movement.currentSpeed;
        animator.SetFloat("currentSpeed", currentSpeed);

        moveDirection = new Vector3(Inputs.MoveInput.x, Movement.velocity.y, Inputs.MoveInput.y);
        animator.SetFloat("velocityX", moveDirection.x);
        animator.SetFloat("velocityY", moveDirection.y);
        animator.SetFloat("velocityZ", moveDirection.z);
        
        isJumping = Controller.isJumping;
        
        animator.SetBool("isJumping", isJumping);
        animator.SetBool("lockOn", Controller.TargetFndr.currentTarget);

        if (inAnAttackState && !isHandlingAttackAnimationLayer)
        {
            isHandlingAttackAnimationLayer = true;
            StartCoroutine(HandleAttackAnimationLayer());
        }
    }

     private IEnumerator HandleAttackAnimationLayer()
    {
        animator.SetLayerWeight(1, 1);
        SwordObject.SetActive(true);

        float transitionTime = 1f;
        float elapsed = 0f;
        while (elapsed < weaponOutTimeAfterAttack)
        {
            if (inAnAttackState)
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
            animator.SetLayerWeight(1, Mathf.Clamp01(transitionTime));

            yield return null;
            
        }
        animator.SetLayerWeight(1, 0f);
        SwordObject.SetActive(false);
        isHandlingAttackAnimationLayer = false;
    }
    public void HitboxOpen() => weaponHitBox.Open(combat.Current, combat.currentAttackDamage, combat.Current.KnockbackStrength, combat.Current.staggerDamage, combat.Current.canKnockdown , combat.Current.type);
    public void HitboxClose() => weaponHitBox.Close();



}
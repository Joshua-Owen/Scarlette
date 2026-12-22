using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [SerializeField] Health ownHealth;
    [SerializeField] HitStop hitStop;
    [SerializeField] Animator playerAnimator;
    public bool isHitBoxOpen;
    AttackData currentAttack;
    readonly HashSet<Hurtbox> alreadyHit = new();
    [SerializeField] float freezeDuration = 0.06f;
    [SerializeField] Transform hitBoxBase;
    [SerializeField] Transform hitBoxTip;
    [SerializeField] float  hitBoxRadius;
    [SerializeField] LayerMask enemyLayer;
    Vector3 prevBase, prevTip;
    readonly Collider[] results = new Collider[16];
    float staggerDamage;
    float attackKnockback;
    float attackDamage;
    bool canKnockdown;
    
    public void Open(AttackData attack, float damage, float knockbackStrength, float staggerDamage, bool canKnockdown, AttackType attackType)
    {
        
        Debug.Log($"Hitbox.Open on {name}", this);
        currentAttack = attack;
        attackDamage = damage;
        this.staggerDamage = staggerDamage;
        attackKnockback = knockbackStrength;
        this.canKnockdown = canKnockdown; 
       
        
        alreadyHit.Clear();
        //debugStamps.Clear();
        prevBase = hitBoxBase.position;
        prevTip = hitBoxTip.position;
        
        isHitBoxOpen = true;

    }
    void LateUpdate()
    {

        if (isHitBoxOpen) CheckHit();
    }


    public void Close() => isHitBoxOpen = false;

    void CheckHit()
    {
        Vector3 baseNow = hitBoxBase.position;
        Vector3 tipNow = hitBoxTip.position;

        const int STEPS = 4;
        for ( var i = 1; i <= STEPS; i++)
        {
            float f = i / (float)STEPS;
            Vector3 b = Vector3.Lerp(prevBase, baseNow, f);
            Vector3 t = Vector3.Lerp(prevTip, tipNow, f);

            //debugStamps.Add((b, t));

            int count = Physics.OverlapCapsuleNonAlloc(b,t,hitBoxRadius, results, enemyLayer, QueryTriggerInteraction.Collide);
        
            for (int j = 0; j < count; j++)
            {
                if (!results[j].TryGetComponent(out Hurtbox hurtbox)) continue;
                if (hurtbox.HealthOwner == ownHealth) continue;
                if(!alreadyHit.Add(hurtbox)) continue;

                hurtbox.ReceiveHit(attackDamage, attackKnockback, staggerDamage, canKnockdown, currentAttack.type);
                var enemyResponse = hurtbox.HealthOwner.GetComponentInChildren<EnemyHitResponse>();
                var enemyAnimator = enemyResponse ? enemyResponse.Animator : null;
                hitStop.Freeze(playerAnimator, enemyAnimator, currentAttack.HitStopDuration );
            }
        
        }
      
        prevBase = baseNow;
        prevTip = tipNow;
    }


//readonly List<(Vector3 b, Vector3 t)> debugStamps = new();

   /* void OnDrawGizmos()
{
     if (hitBoxBase == null || hitBoxTip == null) return;
    Gizmos.color = Color.green;
    DrawWireCapsule(hitBoxBase.position, hitBoxTip.position, hitBoxRadius);
    var color = Color.red;
    color.a = 0.10f;
    Gizmos.color = color;
    foreach (var (b, t) in debugStamps)
        DrawWireCapsule(b, t, hitBoxRadius);

}

static void DrawWireCapsule(Vector3 a, Vector3 b, float r)
{
    Gizmos.DrawWireSphere(a, r);
    Gizmos.DrawWireSphere(b, r);

    Vector3 axis = (b - a).normalized;
    if (axis == Vector3.zero) return;

    // two directions at right angles to the capsule's axis
    Vector3 side = Vector3.Cross(axis, Vector3.up);
    if (side.sqrMagnitude < 0.001f) side = Vector3.Cross(axis, Vector3.right);
    side.Normalize();
    Vector3 up = Vector3.Cross(axis, side);

    Gizmos.DrawLine(a + side * r, b + side * r);
    Gizmos.DrawLine(a - side * r, b - side * r);
    Gizmos.DrawLine(a + up * r, b + up * r);
    Gizmos.DrawLine(a - up * r, b - up * r);
}*/
}
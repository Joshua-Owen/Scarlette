using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] Transform playerTf;
    [SerializeField] Health health;
    public Health HealthOwner => health;
    [SerializeField] Stagger stagger;
    public Stagger StaggerOwner => stagger;
    void Awake()
    {
        playerTf = FindAnyObjectByType<PlayerController>().transform;
    }
    public void ReceiveHit(float attackDamage, float knockbackStrength, float staggerDamage, bool canKnockdown, AttackType currentType)
    {
        HealthOwner.TakeDamage(attackDamage);
        StaggerOwner.ApplyStaggerDamage(staggerDamage, currentType);
        StaggerOwner.ApplyKnockback(knockbackStrength, GetHitPosition(), canKnockdown);
        
    }
     HitPosition GetHitPosition()
    {
        var knockBackDir = transform.position - playerTf.position;

       return Vector3.Dot(transform.forward, knockBackDir) < 0 
       ? HitPosition.Front 
       : HitPosition.Back;
    }
}
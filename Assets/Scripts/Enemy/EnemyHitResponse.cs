using System;
using System.Collections;
using UnityEngine;

public class EnemyHitResponse : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Animator animator;
    [SerializeField] Stagger stagger;
    public Animator Animator => animator;
    public bool isKnockedDown;
    public bool isHit;
    [SerializeField] enemyController enemy;
    [SerializeField] Transform player;
    [SerializeField] float KnockdownThreshold = 1f;

    void OnEnable()
    {
        health.Damaged += OnDamaged;
        stagger.KnockedBack += PlayKnockBackClip;
        health.Died += OnDied;
        stagger.Staggered += PlayStaggeredClip;
    }

    void OnDisable()
    {
        health.Damaged -= OnDamaged;
        stagger.KnockedBack -= stagger.ApplyKnockback;
        stagger.Staggered -= PlayStaggeredClip;

        health.Died -= OnDied;
    }

   
    void OnDamaged(float amount)
    {
        Debug.Log($"Hit for {amount}hp");
        if (health.CurrentHealth <= 0) return;
    }

  
     public void PlayKnockBackClip(float knockbackStrength,HitPosition hitPosition, bool canKnockdown)
    {
        if(stagger.isStaggered) return;
        
        knockbackStrength = stagger.knockbackStrength;
        hitPosition = stagger.hitPosition;

        StartCoroutine(KnockbackClip(knockbackStrength, hitPosition, canKnockdown));
        
    }  


    private IEnumerator KnockbackClip(float strength, HitPosition hitPosition, bool canKnockdown)
    {
        
        if(animator && !health.isDead)
        {
          
            if (stagger.currentStagger < KnockdownThreshold && canKnockdown)
            {
                if(hitPosition == HitPosition.Front && !isKnockedDown )
                {
                    isKnockedDown = true;
                    animator.CrossFadeInFixedTime("FallOnBack", 0.05f);
                    yield return StartCoroutine(ClipComplete(value => isKnockedDown = !value,0));
                }
                else if(hitPosition == HitPosition.Back && !isKnockedDown)
                {
                    isKnockedDown = true;
                    animator.CrossFadeInFixedTime("FallOnFront", 0.05f);
                    yield return StartCoroutine(ClipComplete(value => isKnockedDown = !value,0));
                }
            }
            else
            {
                animator. CrossFadeInFixedTime("Flinch", 0.05f);
                yield return StartCoroutine(ClipComplete(value => isHit = !value,0));
            } 
        } 
    }

    void PlayStaggeredClip() => StartCoroutine(StaggeredState());

    IEnumerator StaggeredState()
    {
        isHit = true;
        animator.CrossFade("Crouching",0.1f);
        
        yield return new WaitForSeconds(5f);

        animator.CrossFade("Crouching Reverse", 0.1f);
        yield return StartCoroutine(ClipComplete(value => isHit = !value,0));
        stagger.ResetStagger();

    }
    void OnDied()
    {   
        
        isKnockedDown = false;
        isHit = false;
        animator.CrossFadeInFixedTime("Dead", 0.05f);
        enemy.enabled = false;
    }

    IEnumerator ClipComplete(Action<bool> onComplete, int layerInt)
    {
        var clipLength = animator.GetCurrentAnimatorClipInfo(layerInt).Length;
    
        yield return new WaitForSeconds(clipLength);
        onComplete.Invoke(true);
    }

    public void RemoveGameObject() =>  Destroy(health.gameObject);
}
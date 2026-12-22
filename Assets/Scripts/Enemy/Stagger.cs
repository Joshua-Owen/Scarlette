using System;
using System.Collections;
using System.Reflection.Metadata.Ecma335;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class Stagger : MonoBehaviour
{
    [SerializeField] Transform player;

    [SerializeField] Health health; 
    float maxStagger = 100f;
    public float currentStagger {get; private set;}
    [SerializeField] float staggerRefreshRate= 3f;
    [SerializeField] float staggerThreshold = 4f;
    [SerializeField] float staggerTimefram = 5f;
    public event Action<float, HitPosition, bool> KnockedBack;
    Rigidbody rb;
    public float knockbackStrength;
    public HitPosition hitPosition;
    public bool canKnockdown;
    public event Action Staggered;
    public bool isStaggered = false;
        void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentStagger = maxStagger;
    }

    void OnEnable()
    {
        //Staggered += ApplyStaggerDamage;
    }

    void OnDisable()
    {
        //Staggered -= ApplyStaggerDamage;
    }

    void LateUpdate()
    {
        StaggerRegen();
    }

    public void ApplyKnockback(float knockbackStrength, HitPosition hitPosition, bool canKnockdown)
    {
        if(isStaggered)return;
        this.knockbackStrength = knockbackStrength;
        this.hitPosition = hitPosition;
        this.canKnockdown = canKnockdown;
        var knockBackDir = transform.position - player.position;
        knockBackDir.y = 0;
        knockBackDir.Normalize();

        KnockedBack?.Invoke(knockbackStrength,hitPosition, canKnockdown );
        
        rb.AddForce(knockBackDir * knockbackStrength, ForceMode.Impulse);
        
    }   
    void StaggerRegen()
    {
        if(currentStagger >= maxStagger) return;

        currentStagger = Mathf.Min(maxStagger, currentStagger + staggerRefreshRate * Time.deltaTime);
    }
    public void ResetStagger()
    {
        currentStagger = maxStagger;
        isStaggered = false;
    }
    public void ApplyStaggerDamage(float amount, AttackType currentType)
    {
       
        //currentStagger -= amount; 
        currentStagger = Mathf.Clamp(currentStagger -= amount, 0, maxStagger);
        Debug.Log($"Stagger damage is {currentStagger}") ;
        if (currentStagger < staggerThreshold && currentType == AttackType.Heavy && !isStaggered)
        {
            //do stagger riposte
            isStaggered = true;
            Staggered?.Invoke();
        }
    }
     

}

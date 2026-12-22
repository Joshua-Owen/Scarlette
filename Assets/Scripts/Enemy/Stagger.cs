using System;

using UnityEngine;
using UnityEngine.UI;

public class Stagger : MonoBehaviour
{
    [SerializeField] Transform player;

    [SerializeField] Health health; 
    [SerializeField] float maxStagger = 100f;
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


    [SerializeField] Slider staggerBar;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentStagger = maxStagger;
        staggerBar.maxValue = maxStagger;
        staggerBar.minValue = 0;
        staggerBar.value = currentStagger;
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
        RefreshStaggerBar();
    }
    public void ResetStagger()
    {
        currentStagger = maxStagger;
        isStaggered = false;
    }
    void RefreshStaggerBar()
    {
        staggerBar.value = currentStagger;
    }
    public void ApplyStaggerDamage(float amount, AttackType currentType)
    {
        if (health.CurrentHealth <= 0f) return;
        //currentStagger -= amount; 
        currentStagger = Mathf.Clamp(currentStagger -= amount, 0, maxStagger);
        RefreshStaggerBar();
        Debug.Log($"Stagger damage is {currentStagger}") ;
        if (currentStagger < staggerThreshold && currentType == AttackType.Heavy && !isStaggered)
        {
            //do stagger riposte
            isStaggered = true;
            Staggered?.Invoke();
        }
    }
     

}

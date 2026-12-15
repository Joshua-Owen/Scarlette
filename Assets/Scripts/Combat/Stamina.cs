using System;
using UnityEngine;
using UnityEngine.UI;

public class Stamina : MonoBehaviour
{
    [SerializeField] float maxStamina = 100f;
    [SerializeField] Slider staminaBar;
    public float currentStamina { get; private set;}
    [SerializeField] PlayerCombat combat;
    [SerializeField] float staminaRate;
    public event Action<float> StaminaChanged;
    float regenTimer;
     void OnEnable()
    {
        StaminaChanged += ReduceStamina;
        StaminaChanged += ReduceStaminaBar;

    }
    void OnDisable()
    {
        StaminaChanged -= ReduceStamina;
        StaminaChanged -= ReduceStaminaBar;

    }
    void Awake()
    {
        currentStamina = maxStamina;
        staminaBar.maxValue = maxStamina;
        staminaBar.minValue = 0;
        
    }
   
    void LateUpdate()
    {
        if(regenTimer > 0f)
        {
            regenTimer -= Time.deltaTime;
            return;
        }

        StaminaRegen();
        StaminaBarRegen();
    }
    public void ReduceStaminaBar(float amount)
    {
        staminaBar.value -= amount;
    }
    public void ReduceStamina(float amount)
    {
        if(currentStamina <= 0f) return;

        currentStamina -= amount;

        
        /*if(currentStamina < amount)
        {
            //stop attack from going through
            //show stamina bar flicker or somethting
            
        }*/
        
        
    }

    public bool EnoughStamina(float amount) => currentStamina >= amount;

    public void StartStaminaReduction(float amount)
    {
        regenTimer = combat.Current.duration * combat.Current.speed;
        
        
        StaminaChanged?.Invoke(amount);
    }
    
    public void StaminaRegen()
    {
        if( currentStamina >= maxStamina) return;

        currentStamina = Mathf.Clamp(currentStamina + (staminaRate * Time.deltaTime),1, maxStamina);
        
    }
    public void StaminaBarRegen()
    {
        if( currentStamina >= maxStamina) return;
        if( currentStamina >= maxStamina) return;
        
        staminaBar.value = Mathf.Clamp(currentStamina + (staminaRate * Time.deltaTime),1, maxStamina);
        
    }
}
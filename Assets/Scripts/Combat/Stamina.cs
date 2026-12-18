using System;
using UnityEngine;
using UnityEngine.UI;

public class Stamina : MonoBehaviour
{
    [SerializeField] float maxStamina = 100f;
    [SerializeField] Slider staminaBar;
    [SerializeField] PlayerCombat combat;
    [SerializeField] float regenTimerBuffer = 2f;
    [SerializeField] float staminaRate = 30f;
    public float CurrentStamina { get; private set;}
    public bool HasStamina => CurrentStamina >= 1f;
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
        CurrentStamina = maxStamina;
        staminaBar.maxValue = maxStamina;
        staminaBar.minValue = 0;
        staminaBar.value = CurrentStamina;
        
    }
   
    void LateUpdate()
    {
        if(regenTimer > 0f)
        {
            regenTimer -= Time.deltaTime;
            return;
        }

        StaminaRegen();
        //StaminaBarRegen();
    }
    public void ReduceStaminaBar(float amount)
    {
        staminaBar.value -= amount;
    }
    public void ReduceStamina(float amount)
    {
        if(CurrentStamina <= 0f) return;

        CurrentStamina -= amount;

        
        /*if(currentStamina < amount)
        {
            //stop attack from going through
            //show stamina bar flicker or somethting
            
        }*/
        
        
    }

    public bool EnoughStamina(float amount) => CurrentStamina >= amount;

    public void StartStaminaReduction(float amount)
    {
        //regenTimer = combat.Current.duration * combat.Current.speed;
        regenTimer = combat.attackDuration + regenTimerBuffer;
        CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        RefreshBar();
    }
    
    public void StaminaRegen()
    {
        if( CurrentStamina >= maxStamina) return;

        CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + staminaRate * Time.deltaTime);
        RefreshBar();
    }

    void RefreshBar()
    {
        staminaBar.value = CurrentStamina;
        //StaminaChanged?.Invoke(CurrentStamina);
    }
    public void StaminaBarRegen()
    {
        if( CurrentStamina >= maxStamina) return;
        if( CurrentStamina >= maxStamina) return;
        
        staminaBar.value = Mathf.Clamp(CurrentStamina + (staminaRate * Time.deltaTime),1, maxStamina);
        
    }
}
using UnityEngine;
using System;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    public float CurrentHealth { get; private set;}
    public event Action<float> Damaged;
    public event Action Died;
    public bool isDead = false;

    [SerializeField] Slider healthBar;
    void Start()
    {
        CurrentHealth = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.minValue = 0;
        healthBar.value = CurrentHealth;
    }

    void UpdateHealthBar()
    {
        healthBar.value = CurrentHealth;
    }
    
    public void TakeDamage(float amount)
    {
       
        CurrentHealth -= amount;
        UpdateHealthBar();
        if (CurrentHealth <= 0f && !isDead)
        {
            isDead = true;
            Died?.Invoke();  
        }
        else
        {
            Damaged?.Invoke(amount );
            
        }
        
        Debug.Log($"current health is {CurrentHealth}");
    }

   
}

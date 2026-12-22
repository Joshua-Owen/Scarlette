using UnityEngine;
using System;
public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    public float CurrentHealth { get; private set;}
    public event Action<float> Damaged;
    public event Action Died;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }
    
    public void TakeDamage(float amount)
    {
        if(CurrentHealth <= 0f) return;

        CurrentHealth -= amount;

        Damaged?.Invoke(amount );
        if (CurrentHealth <= 0f) Died?.Invoke();
        Debug.Log($"current health is {CurrentHealth}");
    }

   
}

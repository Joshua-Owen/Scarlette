using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] Health health;
    public Health Owner => health;

    public void ReceiveHit(float attackDamage)
    {
        health.TakeDamage(attackDamage);
    }
}
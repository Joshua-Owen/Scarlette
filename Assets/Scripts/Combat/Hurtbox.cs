using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] Health health;
    public Health Owner => health;

    public void ReceiveHit(AttackData attack)
    {
        health.TakeDamage(attack.damage);
    }
}
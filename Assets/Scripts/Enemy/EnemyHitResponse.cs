using NUnit.Framework;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyHitResponse : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Animator animator;
    [SerializeField] enemyController enemy;
    [SerializeField] float KnockbackStrength = 1f;
    [SerializeField] Transform player;
    void OnEnable()
    {
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    void OnDamaged(float amount)
    {
        Debug.Log($"Hit for {amount}hp");
        Knockback();
        if(animator) animator.SetTrigger("Hit");

    }

    void Knockback()
    {
        var knockBackDir = transform.position - player.position;
        knockBackDir.y = 0;
        knockBackDir.Normalize();
        
        enemy.GetComponent<Rigidbody>().AddForce(knockBackDir * KnockbackStrength, ForceMode.Impulse);
    }
    void OnDied()
    {
        animator.CrossFade("Dead", 0.05f);
    }
    public void RemoveGameObject() =>  Destroy(health.gameObject);
}